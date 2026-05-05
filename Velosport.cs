using System;
using System.Collections.Generic;
using System.Text;

namespace FitLife
{
    public class Velosport : Treening
    {
        public Velosport() : base("Velosport") { }
        public override double ArvutaKalorid(double kaal, int raskus) =>
            this.Kestus * (raskus / 2.0) * (kaal / 100) * 5;
    }
}
