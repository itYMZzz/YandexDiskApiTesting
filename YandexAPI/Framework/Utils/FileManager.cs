using Aquality.Selenium.Browsers;

namespace Framework.Utils
{
    public static class FileManager
    {
        public static readonly string[] TempFilesDirectory = { "Resources", "temp" };
        
        public static void WriteInFile(
            string fileName,
            string? text = null,
            string[]? fileDirectory = null)
        {

            fileDirectory = fileDirectory ?? TempFilesDirectory;

            var finalPath = PathManager.GetFullPath(fileName, fileDirectory);
    
            AqualityServices.Logger.Info($"Создаем новый файл {finalPath}");
            var streamWriter = new StreamWriter(finalPath);
            
            if (text != null)
            {
                AqualityServices.Logger.Info($"Записываем текст {text} в файл {finalPath}");
                streamWriter.Write(text);
            }
            
            streamWriter.Close();
        }

        public static string GenerateFullFileName(string name, string fileExtension)
        {
            return string.Concat(name.Trim(), fileExtension.Trim());
        }

    }
}
