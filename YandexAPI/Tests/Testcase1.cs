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
            //Сделать экземпляр АПИ клиента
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

            //FileManager.ClearDirectory();
            FileManager.WriteInFile(fileName, randomText);

            var uploadResponse = YandexApiExec.UploadFile(filePath, fileName);
            CustomAsserts.That(uploadResponse.StatusCode.Equals(HttpStatusCode.Created), "Статус код соответствует");
            Assert.Multiple(() =>
            {
                CustomAsserts.That(diskFolderPageObject.UserFileIsExists(fileName), "Добавленый файл отображен на странице");
                CustomAsserts.That(diskFolderPageObject.GetUserFileName(fileName).Contains(fileName), "Имя файла соответствует загруженному");
            });
            
            diskFolderPageObject.OpenUserFile(fileName);
            
            //Убрать в таб менеджер
            AqualityServices.Browser.Tabs().SwitchToLast();
            CustomAsserts.That(diskFolderPageObject.GetFileContent().Equals(randomText), "Текст файла соответствует сгенерированому");
            AqualityServices.Browser.Tabs().Close();
            AqualityServices.Browser.Tabs().SwitchToLast();

            // CustomAsserts.That(YandexApiExec.ChangeFileExtension(fileName, FilesExtensions.JpgImageExtension).StatusCode == HttpStatusCode.Created, "Статус код соответствует");
            Assert.That(YandexApiExec.ChangeFileExtension(fileName, FilesExtensions.JpgImageExtension).StatusCode, Is.EqualTo(HttpStatusCode.Created), "Статус код соответствует");
            var newFileName = Path.ChangeExtension(fileName, FilesExtensions.JpgImageExtension);
            Console.WriteLine(newFileName + "Новое название файла");
            
            CustomAsserts.That(diskFolderPageObject.UserFileIsExists(newFileName), "Файл появился с измененным расширением");

            filePath = PathManager.GetFullPath(newFileName, FileManager.TempFilesDirectory);
            uploadResponse = YandexApiExec.UploadFile(filePath, newFileName);
            Assert.That(uploadResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Проверка статус кода 201");
            AqualityServices.Browser.Refresh();
            diskFolderPageObject.OpenUserFile(newFileName);
            //Assert.True(
            //ImageComparer.AreImagesEqual(diskFolderPageObject.GetOpenedImageScreenshot(), 
            //ImageComparer.LoadImageAsBytes(filePath)));
            var link = YandexApiExec.GetFileLink();
            double similarity = ImageComparer.Compare(filePath,
                link);
            CustomAsserts.That(similarity > 90, "Изображения схожи");
            diskFolderPageObject.CloseImagePreview();
            diskFolderPageObject.MoveToTrash(newFileName);

            Thread.Sleep(TimeSpan.FromSeconds(1));
            Assert.That(YandexApiExec.IsFileInTrash(newFileName), "Файл находится в корзине");
            //AqualityServices.Logger.Info(YandexApiExec.GetTrashContent().Content);
            //Console.WriteLine(YandexApiExec.GetTrashContent().Content);

            AqualityServices.Logger.Info(YandexApiExec.RestoreFileFromTrash(newFileName).StatusCode.ToString() + "Статус код операции восстановления");

            CustomAsserts.That(diskFolderPageObject.UserFileIsExists(newFileName), "Файл существует на границе");
            CustomAsserts.That(YandexApiExec.DeleteFileFromDisk(newFileName, true).StatusCode == HttpStatusCode.NoContent, "Файл удален");
            AqualityServices.Browser.Refresh();
            CustomAsserts.That(!diskFolderPageObject.UserFileIsExists(newFileName), "Файл существует на границе");
        }
    }
}