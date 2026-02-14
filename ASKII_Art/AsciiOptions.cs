using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASKII_Art
{
    internal class AsciiOptions
    {
        private int PixelsInSymbol { get; }
        private double CharAspectRatio { get; }
        private string Ramp { get; }
        private bool Invert { get; }

        public AsciiOptions(int pixelsInSymbol = 5, double charAspectRatio = 1.5, string ramp = "@%#*+=-:.· ", bool invert = false)
        {
            PixelsInSymbol = pixelsInSymbol;
            CharAspectRatio = charAspectRatio;
            Ramp = ramp;
            Invert = invert;
        }

        public int GetPixelsInSymbol() => PixelsInSymbol;
        public double GetCharAspectRatio() => CharAspectRatio;
        public string GetRamp() => Ramp;
        public bool GetInvert() => Invert;
    }
}
