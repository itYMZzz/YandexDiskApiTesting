namespace Framework.Utils
{
    public class PathManager
    {
        public static string GetFullPath(string? fileName = null, string[]? folders = null)
        {
            var fullPath = Directory.GetCurrentDirectory();

            if (folders != null)
            {
                foreach (var folder in folders)
                {
                    fullPath = Path.Combine(fullPath, folder);
                }
            }

            if (fileName != null)
            {
                fullPath = Path.Combine(fullPath, fileName);
            }
            
            return fullPath;
        }
    }
}
