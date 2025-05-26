using Framework.Models;
using Framework.PageObjects;
using Framework.PageObjects.Forms;

namespace Tests
{
    public class Tests : BaseTest
    {
        [Test]
        public void YandexAPITests()
        {
            var diskWelcomePageObject = new DiskWelcomePageObject();
            var authForm = new AuthForm();

            var userCredentials = new UserCredentials();
            userCredentials.Login = Environment.GetEnvironmentVariable("YANDEX_LOGIN");
            Console.WriteLine($"Переменная среды - {userCredentials.Login}");
            userCredentials.Password = Environment.GetEnvironmentVariable("YANDEX_PASSWORD");

            Assert.That(diskWelcomePageObject.State.IsDisplayed, "Yandex Disk Welcome page isn`t displayed");

            diskWelcomePageObject.ClickOnLoginButton();

            authForm.FillField(userCredentials.Login);


        }
    }
}