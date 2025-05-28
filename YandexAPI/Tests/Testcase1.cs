using Aquality.Selenium.Browsers;
using Framework.APIs.YandexApi;
using Framework.Assertions;
using Framework.Browser;
using Framework.Constants;
using Framework.PageObjects;
using Framework.PageObjects.Forms;
using Framework.Utils;
using System.Net;
using Tests.Bases;

namespace Tests
{
    public class Tests : BaseTest
    {
        [Test]
        public void YandexAPITests()
        {
            var diskWelcomePageObject = new DiskWelcomePageObject();
            var diskFolderPageObject = new DiskFolderPageObject();
            var authForm = new AuthForm();

            CustomAsserts.That(diskWelcomePageObject.State.WaitForDisplayed(), "Страница отображена");
            //Assert.That(diskWelcomePageObject.State.IsDisplayed, "Yandex disk welcome page isn`t displayed");

            diskWelcomePageObject.ClickOnLoginButton();
            authForm.CompleteAuthByUsername(TestDataReader.LoadTestData().UserCredentials.Login,
                TestDataReader.LoadTestData().UserCredentials.Password);
            CustomAsserts.That(diskFolderPageObject.State.WaitForDisplayed(), "Страница отображена");

            var fileName = FileManager.GenerateFullFileName(TestDataReader.LoadTestData().TestFileName, FilesExtensions.TextfileExtension);
            var filePath = PathManager.GetFullPath(fileName, FileManager.TempFilesDirectory);
            var randomText = RandomTextGenerator.RandomString();

            FileManager.ClearDirectory();
            FileManager.WriteInFile(fileName, randomText);

            var uploadResponse = YandexApiExec.UploadFile(filePath, fileName);
            CustomAsserts.That(uploadResponse.StatusCode.Equals(HttpStatusCode.Created), "Статус код соответствует");
            
                CustomAsserts.That(diskFolderPageObject.UserFileIsExists(fileName), "Добавленый файл отображен на странице");
                Assert.That(diskFolderPageObject.GetUserFileName(fileName), Is.EqualTo(fileName));
                CustomAsserts.That(diskFolderPageObject.GetUserFileName(fileName).Contains(fileName), "Имя файла соответствует загруженному");
           
            
            diskFolderPageObject.OpenUserFileInNewTab(fileName);
            
            //Убрать в таб менеджер
            AqualityServices.Browser.Tabs().SwitchToLast();
            CustomAsserts.That(diskFolderPageObject.GetFileContent().Equals(randomText), "Текст файла соответствует сгенерированому");
            AqualityServices.Browser.Tabs().Close();
            AqualityServices.Browser.Tabs().SwitchToLast();

        }
    }
}