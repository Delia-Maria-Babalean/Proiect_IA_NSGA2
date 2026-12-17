using System.Collections.Generic;

namespace NSGA2_Viteze
{
    public class Individ
    {
        public double[] Viteze;
        public double Timp;
        public double Cost;

        public int Rang;
        public double Aglomerare;

        public List<Individ> Dominati;
        public int NrDominatori;

        public Individ(double[] viteze)
        {
            Viteze = viteze;
            Timp = Traseu.Timp(viteze);
            Cost = Traseu.Cost(viteze);
        }

        public bool Domina(Individ b)
        {
            bool niciunulMaiProst = Timp <= b.Timp && Cost <= b.Cost;
            bool unulMaiBun = Timp < b.Timp || Cost < b.Cost;
            return niciunulMaiProst && unulMaiBun;
        }
    }
}
