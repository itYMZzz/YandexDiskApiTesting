namespace Framework.Utils
{
    public static class RandomTextGenerator
    {
        private static Random Random = new Random();

        private const string Chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string RandomString(int length = 10)
        {
            return new string(Enumerable.Range(0, length).Select(_ => RandomChar(Chars)).ToArray());
        }

        public static char RandomChar(string chars)
        {
            return chars[Random.Next(chars.Length)];
        }
    }
}
