using SkiaSharp;
using System.Drawing;

namespace Framework.Utils
{
    public static class ImageComparer
    {
        public static bool AreBitmapsEqual(string path1, string path2)
        {
            using var bmp1 = new Bitmap(path1);
            using var bmp2 = new Bitmap(path2);

            if (bmp1.Width != bmp2.Width || bmp1.Height != bmp2.Height)
                return false;

            for (int x = 0; x < bmp1.Width; x++)
            {
                for (int y = 0; y < bmp1.Height; y++)
                {
                    if (bmp1.GetPixel(x, y) != bmp2.GetPixel(x, y))
                        return false;
                }
            }

            return true;
        }

        //public static byte[] LoadImageAsBytes(string path)
        //{
        //    return File.ReadAllBytes(path);
        //}
    }
}
