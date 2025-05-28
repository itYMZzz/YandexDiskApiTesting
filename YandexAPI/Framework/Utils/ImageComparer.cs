namespace Framework.Utils
{
    public static class ImageComparer
    {
        public static bool AreImagesEqual(byte[] image1, byte[] image2)
        {
            if (image1 == null || image2 == null)
            {
                return false;
            }

            if (image1.Length != image2.Length)
            {
                return false;
            }

            for (int i = 0; i < image1.Length; i++)
            {
                if (image1[i] != image2[i])
                {
                    return false;
                }
            }

            return true;
        }

        public static byte[] LoadImageAsBytes(string path)
        {
            return File.ReadAllBytes(path);
        }
    }
}
