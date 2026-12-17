using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NSGA2_Viteze
{
    public class FormPrincipal : Form
    {
        // Controalele ferestrei
        NumericUpDown numPopulatie, numGeneratii, numIncrucisare, numMutatie, numSeed;
        Label lblRezultat;
        PictureBox grafic;
        DataGridView tabel;

        // Rezultatele ultimei rulari
        List<Individ> front = new List<Individ>();
        List<Individ> initiala = new List<Individ>();
        Individ compromis;
        Individ selectat;

        public FormPrincipal()
        {
            Text = "NSGA-II: cu ce viteza sa mergem?";
            Size = new Size(1250, 800);
            Font = new Font("Segoe UI", 9);

            // ---- panoul din stanga: parametrii ----
            Panel stanga = new Panel { Dock = DockStyle.Left, Width = 260 };
            numPopulatie   = AdaugaCamp(stanga, "Marimea populatiei:", 20, 10, 500, 100, 0);
            numGeneratii   = AdaugaCamp(stanga, "Numarul de generatii:", 55, 1, 2000, 200, 0);
            numIncrucisare = AdaugaCamp(stanga, "Prob. de incrucisare:", 90, 0, 1, 0.9m, 2);
            numMutatie     = AdaugaCamp(stanga, "Prob. de mutatie:", 125, 0, 1, 0.1m, 2);
            numSeed        = AdaugaCamp(stanga, "Seed:", 160, 0, 99999, 1, 0);

            Button buton = new Button { Text = "Ruleaza NSGA-II", Location = new Point(10, 200), Size = new Size(235, 40) };
            buton.Click += Ruleaza;
            stanga.Controls.Add(buton);

            lblRezultat = new Label { Location = new Point(10, 255), Size = new Size(240, 300) };
            stanga.Controls.Add(lblRezultat);

            // ---- tabelul de jos: solutiile din front ----
            tabel = new DataGridView
            {
                Dock = DockStyle.Bottom, Height = 230, ReadOnly = true,
                AllowUserToAddRows = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabel.Columns.Add("timp", "Timp (min)");
            tabel.Columns.Add("cost", "Cost (lei)");
            for (int i = 0; i < Traseu.NrTronsoane; i++)
                tabel.Columns.Add("v" + i, Traseu.Nume[i] + " (km/h)");
            tabel.SelectionChanged += RandSelectat;

            // ---- graficul (ocupa restul ferestrei) ----
            grafic = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.White };
            grafic.Paint += DeseneazaGrafic;
            grafic.Resize += (s, e) => grafic.Invalidate();

            Controls.Add(grafic);
            Controls.Add(tabel);
            Controls.Add(stanga);
        }

        NumericUpDown AdaugaCamp(Panel panou, string text, int y, decimal min, decimal max, decimal valoare, int zecimale)
        {
            panou.Controls.Add(new Label { Text = text, Location = new Point(10, y + 3), AutoSize = true });
            NumericUpDown camp = new NumericUpDown
            {
                Minimum = min, Maximum = max, Value = valoare, DecimalPlaces = zecimale,
                Increment = zecimale > 0 ? 0.05m : 10, Location = new Point(170, y), Width = 75
            };
            panou.Controls.Add(camp);
            return camp;
        }

        // ---------------------------------------------------------------------
        // Butonul "Ruleaza"
        // ---------------------------------------------------------------------
        void Ruleaza(object sender, EventArgs e)
        {
            NSGA2 algoritm = new NSGA2((int)numSeed.Value);
            algoritm.MarimePopulatie = (int)numPopulatie.Value;
            algoritm.NrGeneratii = (int)numGeneratii.Value;
            algoritm.ProbIncrucisare = (double)numIncrucisare.Value;
            algoritm.ProbMutatie = (double)numMutatie.Value;

            front = algoritm.Ruleaza();
            initiala = algoritm.PopulatieInitiala;
            compromis = NSGA2.CelMaiBunCompromis(front);
            selectat = null;

            // umplem tabelul
            tabel.Rows.Clear();
            foreach (Individ ind in front)
            {
                object[] rand = new object[2 + Traseu.NrTronsoane];
                rand[0] = ind.Timp.ToString("F1");
                rand[1] = ind.Cost.ToString("F2");
                for (int k = 0; k < Traseu.NrTronsoane; k++)
                    rand[2 + k] = ind.Viteze[k].ToString("F0");
                tabel.Rows.Add(rand);
            }
            tabel.ClearSelection();

            Individ rapid = front[0], ieftin = front[front.Count - 1];
            lblRezultat.Text =
                "Solutii in frontul Pareto: " + front.Count + "\n\n" +
                "Cea mai rapida:\n   " + Descriere(rapid) + "\n\n" +
                "Cea mai ieftina:\n   " + Descriere(ieftin) + "\n\n" +
                "CEL MAI BUN COMPROMIS:\n   " + Descriere(compromis) + "\n   viteze: " +
                string.Join(", ", Array.ConvertAll(compromis.Viteze, v => v.ToString("F0")));
            grafic.Invalidate();
        }

        string Descriere(Individ ind)
        {
            return ind.Timp.ToString("F1") + " min, " + ind.Cost.ToString("F2") + " lei";
        }

        void RandSelectat(object sender, EventArgs e)
        {
            if (tabel.SelectedRows.Count == 0) return;
            selectat = front[tabel.SelectedRows[0].Index];
            grafic.Invalidate();
        }

        // ---------------------------------------------------------------------
        // Desenarea graficului: X = timp, Y = cost
        // ---------------------------------------------------------------------
        void DeseneazaGrafic(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.DrawString("Frontul Pareto: timp vs. cost", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, 60, 8);
            if (front.Count == 0) return;

            // limitele axelor
            double tMin = 90, tMax = 180, cMin = 60, cMax = 105;
            int stanga = 60, sus = 40, latime = grafic.Width - 90, inaltime = grafic.Height - 90;

            // functie care transforma (timp, cost) in pixeli
            Func<double, double, PointF> P = (t, c) => new PointF(
                (float)(stanga + (t - tMin) / (tMax - tMin) * latime),
                (float)(sus + inaltime - (c - cMin) / (cMax - cMin) * inaltime));

            // axele si gradatiile
            g.DrawRectangle(Pens.Black, stanga, sus, latime, inaltime);
            for (double t = tMin; t <= tMax; t += 10)
                g.DrawString(t.ToString(), Font, Brushes.Black, P(t, cMin).X - 10, sus + inaltime + 5);
            for (double c = cMin; c <= cMax; c += 5)
                g.DrawString(c.ToString(), Font, Brushes.Black, stanga - 30, P(tMin, c).Y - 8);
            g.DrawString("Timp (minute)", Font, Brushes.Black, stanga + latime / 2 - 40, sus + inaltime + 25);
            g.DrawString("Cost (lei)", Font, Brushes.Black, 5, sus - 20);

            // populatia initiala = gri, frontul final = albastru
            foreach (Individ ind in initiala)
                Punct(g, P(ind.Timp, ind.Cost), Brushes.LightGray, 6);
            foreach (Individ ind in front)
                Punct(g, P(ind.Timp, ind.Cost), Brushes.RoyalBlue, 8);

            // cel mai bun compromis = verde
            PointF pc = P(compromis.Timp, compromis.Cost);
            Punct(g, pc, Brushes.LimeGreen, 16);
            g.DrawString("cel mai bun compromis\n" + Descriere(compromis), Font, Brushes.DarkGreen, pc.X + 12, pc.Y - 35);

            // solutia selectata in tabel = rosu
            if (selectat != null)
                Punct(g, P(selectat.Timp, selectat.Cost), Brushes.Red, 12);

            // legenda
            Punct(g, new PointF(stanga + latime - 190, sus + 20), Brushes.LightGray, 8);
            g.DrawString("populatia initiala (aleatoare)", Font, Brushes.Black, stanga + latime - 180, sus + 12);
            Punct(g, new PointF(stanga + latime - 190, sus + 40), Brushes.RoyalBlue, 8);
            g.DrawString("frontul Pareto final", Font, Brushes.Black, stanga + latime - 180, sus + 32);
        }

        void Punct(Graphics g, PointF p, Brush culoare, float marime)
        {
            g.FillEllipse(culoare, p.X - marime / 2, p.Y - marime / 2, marime, marime);
        }
    }
}
