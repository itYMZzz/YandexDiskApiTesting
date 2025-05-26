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
            string fileName = RandomTextGenerator.RandomString();
            string randomText = RandomTextGenerator.RandomString();

            FileManager.ClearDirectory();
            FileManager.CreateNewFile(fileName);
            FileManager.WriteInFile(randomText, fileName);

        }
    }
}