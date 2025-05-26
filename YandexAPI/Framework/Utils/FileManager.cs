using Aquality.Selenium.Browsers;

namespace Framework.Utils
{
    public static class FileManager
    {
        private static readonly string[] TempFilesDirectory = { "Resources", "temp" };
        public static void CreateNewFile(
            string fileName = "fileName",
            string fileExtension = ".txt", 
            string[] fileDirectory = null)
        {
            fileName += fileExtension.Trim();

            if(fileDirectory == null)
            {
                fileDirectory = TempFilesDirectory;
            }
            
            var finalPath = PathManager.GetFullPath(fileName, fileDirectory);

            AqualityServices.Logger.Info($"Создаем новый файл {finalPath}");
            File.Create(finalPath).Close();
        }

        public static void WriteInFile(
            string text, 
            string fileName,
            string fileExtension = ".txt",
            string[] fileDirectory = null)
        {
            fileName += fileExtension;

            if (fileDirectory == null)
            {
                fileDirectory = TempFilesDirectory;
            }

            var finalPath = PathManager.GetFullPath(fileName, fileDirectory);

            AqualityServices.Logger.Info($"Записываем текст {text} в файл {finalPath}");
            var streamWriter = new StreamWriter(finalPath);
            streamWriter.Write(text);
            
            streamWriter.Close();
        }

        public static void ClearDirectory(string[] fileDirectory = null)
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
    }
}
