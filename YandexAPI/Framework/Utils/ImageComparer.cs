
using Aquality.Selenium.Browsers;
using System;
using System.Drawing;
using System.Net;

public static class ImageComparer
{
    private const int ImageSimilarityThreshold = 90;
    public static Bitmap LoadImageFromUrl(string url)
    {
        using var webClient = new WebClient();
        using Stream stream = webClient.OpenRead(url);
        return new Bitmap(stream);
    }

    public static Bitmap LoadImageFromFile(string path)
    {
        return new Bitmap(path);
    }

    private static (Bitmap, Bitmap) ResizeToMatch(Bitmap img1, Bitmap img2)
    {
        int width = Math.Min(img1.Width, img2.Width);
        int height = Math.Min(img1.Height, img2.Height);

        Bitmap resized1 = new Bitmap(img1, new Size(width, height));
        Bitmap resized2 = new Bitmap(img2, new Size(width, height));

        return (resized1, resized2);
    }

    public static double CompareImages(Bitmap img1, Bitmap img2)
    {
        (img1, img2) = ResizeToMatch(img1, img2);

        int equalPixels = 0;
        int totalPixels = img1.Width * img1.Height;

        for (int x = 0; x < img1.Width; x++)
        {
            for (int y = 0; y < img1.Height; y++)
            {
                Color c1 = img1.GetPixel(x, y);
                Color c2 = img2.GetPixel(x, y);

                int threshold = 20;

                if (Math.Abs(c1.R - c2.R) < threshold &&
                    Math.Abs(c1.G - c2.G) < threshold &&
                    Math.Abs(c1.B - c2.B) < threshold)
                {
                    equalPixels++;
                }
            }
        }

        double similarity = (double)equalPixels / totalPixels * 100;

        img1.Dispose();
        img2.Dispose();

        return similarity;
    }

    public static double Compare(string localPath, string imageUrl)
    {
        using var localImage = LoadImageFromFile(localPath);
        using var urlImage = LoadImageFromUrl(imageUrl);
        return CompareImages(localImage, urlImage);
    }

    public static bool IsImagesAreEqual(string localPath, string imageUrl)
    {
        return Compare(localPath, imageUrl) > ImageSimilarityThreshold;
    }


}

