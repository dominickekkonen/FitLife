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

            // Lisame treeningute mallid nimekirja
            kava.Add(new Jooksmine());
            kava.Add(new Joutreening());
            kava.Add(new Jooga());
            kava.Add(new Velosport());
            kava.Add(new Ujumine());

            string[] valikud = { "1. VAATA KAVA", "2. TEE TRENNI", "3. PROFIIL", "4. VÄLJU" };
            int valitudIdx = 0;

            while (true)
            {
                JoonistaMenuu(valikud, valitudIdx);
                ConsoleKeyInfo klahv = Console.ReadKey(true);

                if (klahv.Key == ConsoleKey.UpArrow) valitudIdx = (valitudIdx == 0) ? valikud.Length - 1 : valitudIdx - 1;
                else if (klahv.Key == ConsoleKey.DownArrow) valitudIdx = (valitudIdx == valikud.Length - 1) ? 0 : valitudIdx + 1;
                else if (klahv.Key == ConsoleKey.Enter) TeeValik(valitudIdx);
            }
        }

        static void JoonistaMenuu(string[] valikud, int valitud)
        {
            Console.Clear();
            Console.WriteLine($"Tere, {kasutaja.Nimi}! Kasuta nooli ja Enterit:\n");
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
                Console.WriteLine("TÄNASED TREENINGVÕIMALUSED:");
                foreach (var t in kava) Console.WriteLine($"- {t.Nimi}");
            }
            else if (indeks == 1)
            {
                Console.WriteLine("VALI TREENING, MILLE LÄBISID:");
                for (int i = 0; i < kava.Count; i++) Console.WriteLine($"{i + 1}. {kava[i].Nimi}");

                int valik = (int)LoeNumber("\nVali number (1-5): ", 1, 5);
                Treening valitud = kava[valik - 1];

                // --- SIIN ON PARANDUS ---
                int aeg = (int)LoeNumber("Sisesta kestus (5-480 min): ", 5, 480);
                valitud.Kestus = aeg; // Salvestame uue aja objekti sisse

                int raskus = (int)LoeNumber("Sisesta raskusaste (1-10): ", 1, 10);

                double tulemus = valitud.ArvutaKalorid(kasutaja.Kaal, raskus);
                poletatudKokku += tulemus;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nTUBLI! {valitud.Nimi} ({aeg} min) põletas {Math.Round(tulemus)} kcal.");
                Console.ResetColor();
            }
            else if (indeks == 2)
            {
                Console.WriteLine("--- KASUTAJA PROFIIL ---");
                Console.WriteLine($"Nimi: {kasutaja.Nimi}");
                Console.WriteLine($"BMR: {Math.Round(kasutaja.ArvutaBMR())} kcal/p");
                Console.WriteLine($"Täna trenniga põletatud: {Math.Round(poletatudKokku)} kcal");
            }
            else Environment.Exit(0);

            Console.WriteLine("\nVajuta suvalist klahvi naasmiseks...");
            Console.ReadKey();
        }

        static double LoeNumber(string kysimus, double min, double max)
        {
            double nr;
            while (true)
            {
                Console.Write(kysimus);
                if (double.TryParse(Console.ReadLine(), out nr) && nr >= min && nr <= max) return nr;
                Console.WriteLine("Viga! Sisesta korrektne number.");
            }
        }
    }
}