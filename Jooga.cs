using System;
using System.Collections.Generic;
using System.Text;

namespace FitLife
{
    public class Jooga : Treening
    {
        public Jooga() : base("Jooga") { }
        public override double ArvutaKalorid(double kaal, int raskus) =>
            this.Kestus * 3.0;
    }
}
