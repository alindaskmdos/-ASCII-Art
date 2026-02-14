using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASKII_Art
{
    internal class AsciiConverter
    {
        public Bitmap? image;

        public void LoadImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("Файл изображения не найден.", path);

            image = new Bitmap(path);
        }

        public List<List<(int, int, int)>> GetPixelValues(int pixelsInSymbol, double characterAspectRatio, bool isInverted)
        {
            int srcWidth = image.Width;
            int srcHeight = image.Height;

            int pixelsInSymbolX = Math.Max(1, pixelsInSymbol);
            int pixelsInSymbolY = Math.Max(1, (int)Math.Round(pixelsInSymbol * characterAspectRatio));

            int blockW = (int)Math.Ceiling(srcWidth / (double)pixelsInSymbolX);
            int blockH = (int)Math.Ceiling(srcHeight / (double)pixelsInSymbolY);

            List<List<(int, int, int)>> pixelValues = new List<List<(int, int, int)>>();

            for (int i = 0; i < blockH; i++)
            {
                List<(int, int, int)> row = new List<(int, int, int)>();
                for (int j = 0; j < blockW; j++)
                {
                    long sumR = 0, sumG = 0, sumB = 0;
                    int pixelCount = 0;
                    int yStart = i * pixelsInSymbolY;
                    int yEnd = Math.Min((i + 1) * pixelsInSymbolY, srcHeight);
                    int xStart = j * pixelsInSymbolX;
                    int xEnd = Math.Min((j + 1) * pixelsInSymbolX, srcWidth);

                    for (int y = yStart; y < yEnd; y++)
                    {
                        for (int x = xStart; x < xEnd; x++)
                        {
                            Color pixelColor = image.GetPixel(x, y);
                            if (isInverted)
                            {
                                sumR += 255 - pixelColor.R;
                                sumG += 255 - pixelColor.G;
                                sumB += 255 - pixelColor.B;
                            }
                            else
                            {
                                sumR += pixelColor.R;
                                sumG += pixelColor.G;
                                sumB += pixelColor.B;
                            }
                            pixelCount++;
                        }
                    }
                    if (pixelCount > 0)
                    {
                        int avgR = (int)(sumR / pixelCount);
                        int avgG = (int)(sumG / pixelCount);
                        int avgB = (int)(sumB / pixelCount);
                        row.Add((avgR, avgG, avgB));
                    }
                    else
                    {
                        row.Add((0, 0, 0));
                    }
                }
                pixelValues.Add(row);
            }

            return pixelValues;
        }

        public int GetBrightness((int, int, int) rgb)
        {
            return (int)(0.2126 * rgb.Item1 + 0.7152 * rgb.Item2 + 0.0722 * rgb.Item3);
        }

        private char GetAsciiSymbol(string ramp, int brightness)
        {
            var idx = brightness * (ramp.Length - 1) / 255;
            return ramp[idx];
        }

        public string CreateAsciiArt(List<List<(int, int, int)>> pixelValues, string ramp)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var row in pixelValues)
            {
                foreach (var rgb in row)
                {
                    int brightness = GetBrightness(rgb);
                    char asciiChar = GetAsciiSymbol(ramp, brightness);
                    sb.Append(asciiChar);
                }
                sb.AppendLine();
            }
            var asciiArt = sb.ToString();

            return asciiArt;
        }

        public void SaveAsciiToFile(string asciiArt, string outputPath)
        {
            File.WriteAllText(outputPath, asciiArt);
        }

        public void DisposeImage()
        {
            image.Dispose();
        }
    }
}
