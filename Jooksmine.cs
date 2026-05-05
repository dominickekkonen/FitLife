using System;
using System.Collections.Generic;
using System.Text;

namespace FitLife
{
    public class Jooksmine : Treening
    {
        public Jooksmine() : base("Jooksmine") { }
        public override double ArvutaKalorid(double kaal, int raskus) =>
            this.Kestus * (raskus * 1.1) * (kaal / 100);
    }
}
