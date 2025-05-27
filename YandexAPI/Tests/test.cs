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
            string fileName = "text";
                //RandomTextGenerator.RandomString();
            string randomText = RandomTextGenerator.RandomString();

            FileManager.ClearDirectory();
            FileManager.WriteInFile(fileName);
            //var file = FileManager.WriteInFile(fileName, randomText);
            
            var uploadResponse = YandexApiExec.UploadFile(fileName+".txt", "C:\\Users\\korne\\Documents\\GitHub\\YandexAPI\\YandexAPI\\Tests\\bin\\Debug\\net8.0\\Resources\\temp\\", "disk:/Resources/");

        }
    }
}