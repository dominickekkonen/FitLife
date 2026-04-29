using System;

namespace FitLife
{
    class Program
    {
        static Inimene kasutaja = new Inimene();
        static List<Treening> kava = new List<Treening>();
        static double poletatudKokku = 0;

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            kasutaja.Registreeri();

            kava.Add(new Jooksmine());
            kava.Add(new Joutreening());
            kava.Add(new Jooga());
            kava.Add(new Velosport());
            kava.Add(new Ujumine());

            string[] valikud = { "1. VAATA KAVA", "2. TEE TRENNI", "3. PROFIIL", "4. VÄLJU" };
            int valitud = 0;

            while (true)
            {
                JoonistaMenuu(valikud, valitud);
                ConsoleKeyInfo klahv = Console.ReadKey(true);

                if (klahv.Key == ConsoleKey.UpArrow) valitud = (valitud == 0) ? valikud.Length - 1 : valitud - 1;
                else if (klahv.Key == ConsoleKey.DownArrow) valitud = (valitud == valikud.Length - 1) ? 0 : valitud + 1;
                else if (klahv.Key == ConsoleKey.Enter) TeeValik(valitud);
            }
        }

        static void JoonistaMenuu(string[] valikud, int valitud)
        {
            Console.Clear();
            Console.WriteLine($"Tere, {kasutaja.Nimi}! Valiku tegemiseks kasuta nooli:\n");
            for (int i = 0; i < valikud.Length; i++)
            {
                if (i == valitud)
                {
                    Console.BackgroundColor = ConsoleColor.Cyan;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"> {valikud[i]} ");
                    Console.ResetColor();
                }
                else Console.WriteLine($"  {valikud[i]} ");
            }
        }

        static void TeeValik(int indeks)
        {
            Console.Clear();
            if (indeks == 0)
            {
                Console.WriteLine("SAADAVAL TREENINGUD:");
                foreach (var t in kava) Console.WriteLine($"- {t.Nimi}");
            }
            else if (indeks == 1)
            {
                Console.WriteLine("VALI TREENING (1-5):");
                for (int i = 0; i < kava.Count; i++) Console.WriteLine($"{i + 1}. {kava[i].Nimi}");

                int valik = (int)LoeTurvalineArv("\nVali number: ", 1, 5);
                Treening valitud = kava[valik - 1];

                valitud.Kestus = (int)LoeTurvalineArv("Sisesta kestus (5-480 min): ", 5, 480);
                int raskus = (int)LoeTurvalineArv("Sisesta raskusaste/takistus (1-10): ", 1, 10);

                double tulemus = valitud.ArvutaKalorid(kasutaja.Kaal, raskus);
                poletatudKokku += tulemus;
                Console.WriteLine($"\nPõletasid {Math.Round(tulemus)} kcal!");
            }
            else if (indeks == 2)
            {
                Console.WriteLine($"KASUTAJA: {kasutaja.Nimi}");
                Console.WriteLine($"BMR: {Math.Round(kasutaja.ArvutaBMR())} kcal/p");
                Console.WriteLine($"Täna põletatud: {Math.Round(poletatudKokku)} kcal");
            }
            else Environment.Exit(0);

            Console.WriteLine("\nVajuta klahvi naasmiseks...");
            Console.ReadKey();
        }

        static double LoeTurvalineArv(string kysimus, double min, double max)
        {
            double nr;
            while (true)
            {
                Console.Write(kysimus);
                if (double.TryParse(Console.ReadLine(), out nr) && nr >= min && nr <= max) return nr;
                Console.WriteLine("Vigane sisend!");
            }
        }
    }
}