namespace NSGA2_Viteze
{
    // PROBLEMA: traseul are 6 tronsoane. Pe fiecare alegem o viteza.
    //   Obiectivul 1: timpul de calatorie (minute) -> cat mai mic
    //   Obiectivul 2: costul benzinei (lei)        -> cat mai mic
    // Cu cat mergem mai repede, timpul scade, dar costul creste.
    public static class Traseu
    {
        public static string[] Nume      = { "Iesire din oras", "Drum national", "Localitate", "Drum expres", "Autostrada", "Intrare in oras" };
        public static double[] Lungime   = {  8, 40,  5,  35,  60,  7 };   // km
        public static double[] VitezaMin = { 30, 50, 30,  60,  70, 30 };   // km/h
        public static double[] VitezaMax = { 50, 90, 50, 110, 130, 50 };   // km/h

        public const double PretLitru = 7.5;   // lei

        public static int NrTronsoane = Lungime.Length;

        // Consumul masinii (litri la 100 km) cand merge cu viteza v
        public static double Consum(double v)
        {
            return 4 + 0.0004 * v * v;
        }

        // Obiectivul 1: timpul total, in minute (timp = distanta / viteza)
        public static double Timp(double[] viteze)
        {
            double ore = 0;
            for (int i = 0; i < NrTronsoane; i++)
                ore += Lungime[i] / viteze[i];
            return ore * 60;
        }

        // Obiectivul 2: costul benzinei, in lei
        public static double Cost(double[] viteze)
        {
            double litri = 0;
            for (int i = 0; i < NrTronsoane; i++)
                litri += Lungime[i] / 100 * Consum(viteze[i]);
            return litri * PretLitru;
        }
    }
}
