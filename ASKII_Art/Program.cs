namespace ASKII_Art
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AsciiOptions asciiOptions = new AsciiOptions();
            AsciiConverter converter = new AsciiConverter();

            converter.LoadImage("input.jpg");

            var pivelValues = converter.GetPixelValues(asciiOptions.GetPixelsInSymbol(), asciiOptions.GetCharAspectRatio(), asciiOptions.GetInvert());

            var asciiArt = converter.CreateAsciiArt(pivelValues, asciiOptions.GetRamp());

            converter.SaveAsciiToFile(asciiArt, "output.txt");

            converter.DisposeImage();
        }
    }
}
