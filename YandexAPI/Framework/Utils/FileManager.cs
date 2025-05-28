using AngleSharp.Text;
using Aquality.Selenium.Browsers;
using Framework.Constants;

namespace Framework.Utils
{
    public static class FileManager
    {
        private static readonly string[] TempFilesDirectory = { "Resources", "temp" };
        //public static void CreateNewFile(
        //    string fileName = "fileName",
        //    string fileExtension = FilesExtensions.TextfileExtension, 
        //    string[]? fileDirectory = null)
        //{
        //    fileName += fileExtension.Trim();

        //    fileDirectory = fileDirectory ?? TempFilesDirectory;

        //    var finalPath = PathManager.GetFullPath(fileName, fileDirectory);

            
        //    File.Create(finalPath).Close();
        //}

        public static string WriteInFile(
            string fileName,
            string? text = null,
            string fileExtension = FilesExtensions.TextfileExtension,
            string[]? fileDirectory = null)
        {
            fileName += fileExtension;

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
            return finalPath;
        }

        public static void ClearDirectory(string[]? fileDirectory = null)
        {
            if (fileDirectory == null)
            {
                fileDirectory = TempFilesDirectory;
            }
            var finalPath = PathManager.GetFullPath(folders: fileDirectory);
            var files = Directory.GetFiles(finalPath);
            foreach (var file in files)
            {
                AqualityServices.Logger.Info($"Удаляем файл: {file}");
                File.Delete(file);
            }
        }

        public static string GenerateFullFileName(string name, string fileExtension)
        {
            return string.Concat(name.Trim(), fileExtension.Trim());
        }
    }
}
