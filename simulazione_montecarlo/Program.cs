namespace simulazione_montecarlo
{
    internal class Program
    {

        static double Simulazione_lancio(int A)
        {
            int lato = 0, x, y, nLanciQ1 = 0, nLanci = 1000000;
            double areaF;

            while (lato * lato < A)
            {
                lato++;
            }

            Random rnd = new Random();

            for (int i = 0; i < nLanci; i++)
            {

                x = rnd.Next(0, lato);
                y = rnd.Next(0, lato);

                if (x < lato / 2)
                {
                    nLanciQ1 = nLanciQ1 + 1;
                }

            }

            areaF = (double)nLanciQ1 / nLanci;

            return areaF * A;
        }
        static void Main(string[] args)
        {
            int Area;

            Console.Write("Inserisci Area: ");
            Area=Convert.ToInt32(Console.ReadLine());

            Simulazione_lancio(Area);

            Console.WriteLine();

            Console.Write("Area calcolata tramite la simulazione: " + Simulazione_lancio(Area));
        }
    }
}
