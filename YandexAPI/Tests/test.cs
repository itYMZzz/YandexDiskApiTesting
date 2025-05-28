using Framework.APIs.YandexApi;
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
            //Добавить генератор имени отдельно от метода Записи. 
            string fileName = RandomTextGenerator.RandomString();
            string randomText = RandomTextGenerator.RandomString();

            FileManager.ClearDirectory();
            FileManager.WriteInFile(fileName);
            var file = FileManager.WriteInFile(fileName, randomText);
            
            //Здесь нужно передать просто путь к файлу который сгенерировалии, его нужно вернуть отдельно, я думаю, а не через writeFile
            //Возможно - сделать новый метод для получения пути по названию файла, либо, все же, обойтись таким вариантом чтобы не делать лишнюю работу
            
            var uploadResponse = YandexApiExec.UploadFile(file, fileName);

        }
    }
}