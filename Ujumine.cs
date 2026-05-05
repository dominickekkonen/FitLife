using System;
using System.Collections.Generic;
using System.Text;

namespace FitLife
{
    public class Ujumine : Treening
    {
        public Ujumine() : base("Ujumine") { }
        public override double ArvutaKalorid(double kaal, int raskus) =>
            this.Kestus * 7.0 * (raskus / 5.0);
    }
}
