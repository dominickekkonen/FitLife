using System;
using System.Collections.Generic;
using System.Text;

namespace FitLife
{
    public abstract class Treening : ITreenitav
    {
        public string Nimi { get; set; }
        public int Kestus { get; set; }

        public Treening(string nimi) { Nimi = nimi; }

        public abstract double ArvutaKalorid(double kaal, int raskus);
    }
}
