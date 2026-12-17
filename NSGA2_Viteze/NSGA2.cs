using System;
using System.Collections.Generic;

namespace NSGA2_Viteze
{
    public class NSGA2
    {
        public int MarimePopulatie = 100;
        public int NrGeneratii = 200;
        public double ProbIncrucisare = 0.9;
        public double ProbMutatie = 0.1;

        public List<Individ> PopulatieInitiala;

        private Random rnd;

        public NSGA2(int seed)
        {
            rnd = new Random(seed);
        }

        public List<Individ> Ruleaza()
        {
            List<Individ> populatie = new List<Individ>();
            for (int i = 0; i < MarimePopulatie; i++)
                populatie.Add(new Individ(VitezeAleatoare()));
            PopulatieInitiala = new List<Individ>(populatie);

            foreach (List<Individ> front in SortareFronturi(populatie))
                CalculeazaAglomerare(front);

            for (int g = 1; g <= NrGeneratii; g++)
            {
                List<Individ> copii = new List<Individ>();
                while (copii.Count < MarimePopulatie)
                {
                    Individ tata = Turnir(populatie);
                    Individ mama = Turnir(populatie);
                    double[] copil = Incrucisare(tata.Viteze, mama.Viteze);
                    Mutatie(copil);
                    copii.Add(new Individ(copil));
                }

                List<Individ> toti = new List<Individ>(populatie);
                toti.AddRange(copii);

                populatie = new List<Individ>();
                foreach (List<Individ> front in SortareFronturi(toti))
                {
                    CalculeazaAglomerare(front);

                    if (populatie.Count + front.Count <= MarimePopulatie)
                    {
                        populatie.AddRange(front);
                    }
                    else
                    {
                        front.Sort((a, b) => b.Aglomerare.CompareTo(a.Aglomerare));
                        int locuriLibere = MarimePopulatie - populatie.Count;
                        populatie.AddRange(front.GetRange(0, locuriLibere));
                        break;
                    }
                }
            }

            List<Individ> rezultat = new List<Individ>();
            foreach (Individ ind in SortareFronturi(populatie)[0])
                if (!rezultat.Exists(r => r.Timp == ind.Timp && r.Cost == ind.Cost))
                    rezultat.Add(ind);
            rezultat.Sort((a, b) => a.Timp.CompareTo(b.Timp));
            return rezultat;
        }

        public static List<List<Individ>> SortareFronturi(List<Individ> pop)
        {
            List<List<Individ>> fronturi = new List<List<Individ>>();
            List<Individ> front = new List<Individ>();

            foreach (Individ p in pop)
            {
                p.Dominati = new List<Individ>();
                p.NrDominatori = 0;
                foreach (Individ q in pop)
                {
                    if (p.Domina(q)) p.Dominati.Add(q);
                    else if (q.Domina(p)) p.NrDominatori++;
                }
                if (p.NrDominatori == 0)
                {
                    p.Rang = 1;
                    front.Add(p);
                }
            }

            while (front.Count > 0)
            {
                fronturi.Add(front);
                List<Individ> urmatorul = new List<Individ>();
                foreach (Individ p in front)
                {
                    foreach (Individ q in p.Dominati)
                    {
                        q.NrDominatori--;
                        if (q.NrDominatori == 0)
                        {
                            q.Rang = fronturi.Count + 1;
                            urmatorul.Add(q);
                        }
                    }
                }
                front = urmatorul;
            }
            return fronturi;
        }

        public static void CalculeazaAglomerare(List<Individ> front)
        {
            int n = front.Count;
            foreach (Individ ind in front)
                ind.Aglomerare = 0;

            front.Sort((a, b) => a.Timp.CompareTo(b.Timp));
            front[0].Aglomerare = double.PositiveInfinity;
            front[n - 1].Aglomerare = double.PositiveInfinity;
            double latimeTimp = front[n - 1].Timp - front[0].Timp;
            for (int i = 1; i < n - 1; i++)
                if (latimeTimp > 0)
                    front[i].Aglomerare += (front[i + 1].Timp - front[i - 1].Timp) / latimeTimp;

            front.Sort((a, b) => a.Cost.CompareTo(b.Cost));
            front[0].Aglomerare = double.PositiveInfinity;
            front[n - 1].Aglomerare = double.PositiveInfinity;
            double latimeCost = front[n - 1].Cost - front[0].Cost;
            for (int i = 1; i < n - 1; i++)
                if (latimeCost > 0)
                    front[i].Aglomerare += (front[i + 1].Cost - front[i - 1].Cost) / latimeCost;
        }

        private Individ Turnir(List<Individ> pop)
        {
            Individ a = pop[rnd.Next(pop.Count)];
            Individ b = pop[rnd.Next(pop.Count)];
            if (a.Rang != b.Rang)
                return a.Rang < b.Rang ? a : b;
            return a.Aglomerare > b.Aglomerare ? a : b;
        }

        private double[] Incrucisare(double[] tata, double[] mama)
        {
            double[] copil = (double[])tata.Clone();
            if (rnd.NextDouble() < ProbIncrucisare)
            {
                for (int k = 0; k < copil.Length; k++)
                {
                    double a = rnd.NextDouble();
                    copil[k] = a * tata[k] + (1 - a) * mama[k];
                }
            }
            return copil;
        }

        private void Mutatie(double[] v)
        {
            for (int k = 0; k < v.Length; k++)
            {
                if (rnd.NextDouble() < ProbMutatie)
                {
                    double min = Traseu.VitezaMin[k];
                    double max = Traseu.VitezaMax[k];
                    v[k] += (rnd.NextDouble() * 2 - 1) * 0.1 * (max - min);
                    v[k] = Math.Max(min, Math.Min(max, v[k]));
                }
            }
        }

        private double[] VitezeAleatoare()
        {
            double[] v = new double[Traseu.NrTronsoane];
            for (int k = 0; k < v.Length; k++)
                v[k] = Traseu.VitezaMin[k] + rnd.NextDouble() * (Traseu.VitezaMax[k] - Traseu.VitezaMin[k]);
            return v;
        }

        public static Individ CelMaiBunCompromis(List<Individ> front)
        {
            double tMin = double.MaxValue, tMax = double.MinValue;
            double cMin = double.MaxValue, cMax = double.MinValue;
            foreach (Individ ind in front)
            {
                tMin = Math.Min(tMin, ind.Timp); tMax = Math.Max(tMax, ind.Timp);
                cMin = Math.Min(cMin, ind.Cost); cMax = Math.Max(cMax, ind.Cost);
            }

            Individ celMaiBun = front[0];
            double distantaMinima = double.MaxValue;
            foreach (Individ ind in front)
            {
                double t = (ind.Timp - tMin) / (tMax - tMin);
                double c = (ind.Cost - cMin) / (cMax - cMin);
                double distanta = Math.Sqrt(t * t + c * c);
                if (distanta < distantaMinima)
                {
                    distantaMinima = distanta;
                    celMaiBun = ind;
                }
            }
            return celMaiBun;
        }
    }
}
