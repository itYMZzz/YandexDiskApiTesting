using Framework.APIs.YandexApi;
using Framework.Constants;
using Framework.PageObjects;
using Framework.PageObjects.Forms;
using Framework.Utils;
using Tests.Bases;

namespace Tests
{
    public class Test
    {
        [Test]
        public void test()
        {
            //var fileName = FileManager.GenerateFullFileName(RandomTextGenerator.RandomString(), FilesExtensions.TextfileExtension);
            //Как объяснить появление директории для хранения файлов ,если в тести она не указана и я использую дефолтную

            // var filePath = PathManager.GetFullPath(fileName, FileManager.TempFilesDirectory);

            //var randomText = RandomTextGenerator.RandomString();

            // FileManager.ClearDirectory();
            //FileManager.WriteInFile(fileName);
            //var link = YandexApiExec.GetFileLink();
            //double similarity = ImageComparer.Compare(@"C:\Users\korne\Documents\GitHub\YandexAPI\YandexAPI\Tests\bin\Debug\net8.0\Resources\temp\file.jpg",
            //    link);
            //if (similarity >= 90)
            //{
            //    Console.WriteLine($"Изображения похожи на {similarity:F2}%");
            //}
            //else
            //{
            //    Console.WriteLine($"Сходство слишком низкое: {similarity:F2}%");
            //}

            var response =  YandexApiExec.DeleteFileFromDisk("file.jpg", true);
            Console.WriteLine(response.StatusCode + " - Status code");
        }
    }
}