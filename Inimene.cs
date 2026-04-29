namespace FitLife
{
    public class Inimene
    {
        public string Nimi { get; set; }
        public double Kaal { get; set; }
        public double Pikkus { get; set; }
        public int Vanus { get; set; }

        public void Registreeri()
        {
            Console.Clear();
            Console.WriteLine("--- KASUTAJA REGISTREERIMINE ---");
            Console.Write("Sisesta nimi: ");
            Nimi = Console.ReadLine();

            Kaal = LoeTurvalineArv("Sisesta kaal (kg) [30-250]: ", 30, 250);
            Pikkus = LoeTurvalineArv("Sisesta pikkus (cm) [100-250]: ", 100, 250);
            Vanus = (int)LoeTurvalineArv("Sisesta vanus [10-110]: ", 10, 110);
        }

        private double LoeTurvalineArv(string kysimus, double min, double max)
        {
            double tulemus;
            while (true)
            {
                Console.Write(kysimus);
                if (double.TryParse(Console.ReadLine(), out tulemus) && tulemus >= min && tulemus <= max)
                    return tulemus;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"VIGA: Sisesta number vahemikus {min}-{max}!");
                Console.ResetColor();
            }
        }

        public double ArvutaBMR()
        {
            return (10 * Kaal) + (6.25 * Pikkus) - (5 * Vanus) + 5;
        }
    }
}
