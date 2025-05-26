using Framework.PageObjects;
using Framework.PageObjects.Forms;
using Framework.Utils;
using Tests.Bases;

namespace Tests
{
    public class Tests : BaseTest
    {
        [Test]
        public void YandexAPITests()
        {
            var diskWelcomePageObject = new DiskWelcomePageObject();
            var authForm = new AuthForm();

            Assert.That(diskWelcomePageObject.State.IsDisplayed, "Yandex disk welcome page isn`t displayed");

            diskWelcomePageObject.ClickOnLoginButton();

            authForm.CompleteAuth(TestDataReader.LoadTestData().UserCredentials.Login,
                TestDataReader.LoadTestData().UserCredentials.Password);


        }
    }
}