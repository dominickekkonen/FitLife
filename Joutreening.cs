using System;
using System.Collections.Generic;
using System.Text;

namespace FitLife
{
    public class Joutreening : Treening
    {
        public Joutreening() : base("Jõutreening") { }
        public override double ArvutaKalorid(double kaal, int raskus) =>
            this.Kestus * 6.5 * (raskus / 5.0);
    }
}
