using System;
using System.Collections.Generic;
using System.Text;

namespace FitLife
{
    public class Jooksmine : Treening
    {
        public Jooksmine() : base("Jooksmine") { }
        public override double ArvutaKalorid(double kaal, int raskus) => Kestus * (raskus * 1.2) * (kaal / 100);
    }
}
