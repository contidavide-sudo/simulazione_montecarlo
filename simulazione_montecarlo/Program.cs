namespace simulazione_montecarlo
{
    internal class Program
    {

        static double Simulazione_lancio(int lato1, int lato2)
        {
            int x, y, nLanciQ1 = 0, nLanci = 1000000, A;
            double areaF = 0;

            A = lato1 * lato2;

            Random rnd = new Random();

            for (int i = 0; i < nLanci; i++)
            {

                x = rnd.Next(0, lato1);
                y = rnd.Next(0, lato2);

                if (x < lato1 / 5)
                {
                    nLanciQ1 = nLanciQ1 + 1;
                }

                areaF = (double)nLanciQ1 / i * A;
                if(areaF > (A/5 - 0.005) && areaF < (A/5 +0.005))
                {
                    Console.WriteLine(i);
                    break;
                }
                //Console.WriteLine("L' area del rettangolo minore è: " + areaF);
            }

            return areaF;
        }
        static void Main(string[] args)
        {
            int l1, l2;

            Console.WriteLine("Inserisci base e altezza: ");
            l1 = Convert.ToInt32(Console.ReadLine());
            l2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            Console.Write("Area calcolata tramite la simulazione: " + Simulazione_lancio(l1, l2));
        }
    }
}
