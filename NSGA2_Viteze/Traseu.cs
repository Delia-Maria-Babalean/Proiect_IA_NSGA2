namespace NSGA2_Viteze
{
   
    public static class Traseu
    {
        public static string[] Nume      = { "Iesire din oras", "Drum national", "Localitate", "Drum expres", "Autostrada", "Intrare in oras" };
        public static double[] Lungime   = {  8, 40,  5,  35,  60,  7 };  
        public static double[] VitezaMin = { 30, 50, 30,  60,  70, 30 };   
        public static double[] VitezaMax = { 50, 90, 50, 110, 130, 50 };   

        public const double PretLitru = 7.5;  

        public static int NrTronsoane = Lungime.Length;


        public static double Consum(double v)
        {
            return 4 + 0.0004 * v * v;
        }


        public static double Timp(double[] viteze)
        {
            double ore = 0;
            for (int i = 0; i < NrTronsoane; i++)
                ore += Lungime[i] / viteze[i];
            return ore * 60;
        }


        public static double Cost(double[] viteze)
        {
            double litri = 0;
            for (int i = 0; i < NrTronsoane; i++)
                litri += Lungime[i] / 100 * Consum(viteze[i]);
            return litri * PretLitru;
        }
    }
}
