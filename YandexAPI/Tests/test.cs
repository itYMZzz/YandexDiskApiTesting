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
            var fileName = FileManager.GenerateFullFileName(RandomTextGenerator.RandomString(), FilesExtensions.TextfileExtension);
            //Как объяснить появление директории для хранения файлов ,если в тести она не указана и я использую дефолтную
            
            var filePath = PathManager.GetFullPath(fileName, FileManager.TempFilesDirectory);
           
            var randomText = RandomTextGenerator.RandomString();

            FileManager.ClearDirectory();
            FileManager.WriteInFile(fileName);
            //var file = FileManager.WriteInFile(fileName, randomText);
            
            //Здесь нужно передать просто путь к файлу который сгенерировалии, его нужно вернуть отдельно, я думаю, а не через writeFile
            //Возможно - сделать новый метод для получения пути по названию файла, либо, все же, обойтись таким вариантом чтобы не делать лишнюю работу
            
            var uploadResponse = YandexApiExec.UploadFile(filePath, fileName);

        }
    }
}