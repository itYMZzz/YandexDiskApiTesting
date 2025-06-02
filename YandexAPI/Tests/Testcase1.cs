using Framework.APIs.YandexApi;
using Framework.Assertions;
using Framework.Browser;
using Framework.Constants;
using Framework.CustomWrappers;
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

            CustomAsserts.That(diskWelcomePageObject.State.WaitForDisplayed(), "Главная страница отображена");
            
            diskWelcomePageObject.ClickOnLoginButton();

            CustomLogger.Info("Авторизируемся на сайте");
                
            authForm.CompleteAuth(TestDataReader.LoadTestData().UserCredentials.Login,
                TestDataReader.LoadTestData().UserCredentials.Password);

            CustomAsserts.That(diskFolderPageObject.State.WaitForDisplayed(), "Страница Яндекс диск отображена");

            CustomLogger.Info("Генерируем файл со случайным текстом");

            var fileName = FileManager.GenerateFullFileName(
                TestDataReader.LoadTestData().TestFileName,
                FilesExtensions.TextfileExtension);
            var filePath = PathManager.GetFullPath(fileName, FileManager.TempFilesDirectory);
            var randomText = RandomTextGenerator.RandomString();
            FileManager.WriteInFile(fileName, randomText);

            CustomLogger.Info("Загружаем сгенерированный файл с помощью API запроса");
            
            var uploadResponse = YandexApiExec.UploadFile(filePath, fileName, ApiClient);

            CustomAsserts.That(uploadResponse.StatusCode.Equals(HttpStatusCode.Created), "Статус код соответствует ТК");
            Assert.Multiple(() =>
            {
                CustomAsserts.That(diskFolderPageObject.UserFileIsExists(fileName), "Добавленый файл отображен на странице");
                CustomAsserts.That(diskFolderPageObject.GetUserFileName(fileName).Contains(fileName), "Имя файла соответствует загруженному");
            });

            CustomLogger.Info("Открываем файл в новой вкладке");
            diskFolderPageObject.OpenUserFile(fileName);
            TabsManager.SwitchToLastTab();

            CustomAsserts.That(diskFolderPageObject.GetFileContent().Equals(randomText), "Контент файла соответствует отправленому");

            TabsManager.CloseTab();
            TabsManager.SwitchToLastTab();
            
            CustomLogger.Info("Меняем расширения файла на ЯДиске с помощью Api запроса");
            CustomAsserts.That(YandexApiExec.ChangeFileExtension(fileName, FilesExtensions.JpgImageExtension, ApiClient).StatusCode.Equals(HttpStatusCode.Created), "Статус код соответствует ТК");

            CustomLogger.Info("Формируем название файла с новым расширением");
            fileName = Path.ChangeExtension(fileName, FilesExtensions.JpgImageExtension);
            filePath = PathManager.GetFullPath(fileName, FileManager.TempFilesDirectory);

            CustomAsserts.That(diskFolderPageObject.UserFileIsExists(fileName), "Файл появился с измененным расширением");

            CustomLogger.Info("Загружаем файл с таким же названием и расширением как на диске с помощью Api запроса");
            uploadResponse = YandexApiExec.UploadFile(filePath, fileName, ApiClient);
            Assert.That(uploadResponse.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Статус код соответствует ТК");

            BrowserHandler.RefreshPage();
            diskFolderPageObject.OpenUserFile(fileName);
            
            CustomAsserts.That(ImageComparer.IsImagesAreEqual(filePath, YandexApiExec.GetFileLink(fileName, ApiClient)), "Изображения схожи");
            diskFolderPageObject.CloseImagePreview();
            diskFolderPageObject.MoveToTrash(fileName);

            Thread.Sleep(TimeSpan.FromSeconds(SettingsManager.TimeoutApiRequest));

            CustomAsserts.That(YandexApiExec.IsFileInTrash(fileName), "Файл находится в корзине");
            
            YandexApiExec.RestoreFileFromTrash(fileName);
            CustomAsserts.That(diskFolderPageObject.UserFileIsExists(fileName), "Файл отображен на странице");
            CustomAsserts.That(YandexApiExec.DeleteFileFromDisk(fileName, isPermanently: true, ApiClient).StatusCode == HttpStatusCode.NoContent, "Файл удален");

            BrowserHandler.RefreshPage();
            CustomAsserts.That(!diskFolderPageObject.UserFileIsExists(fileName), "Файл не отображен на странице");
        }
    }
}
