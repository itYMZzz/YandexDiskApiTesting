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
            var diskFolderPageObject = new DiskFolderPageObject();

            var authForm = new AuthForm();
            //WaitForDisplayed vs IsDisplayed??? Choose ur fighter=)
            Assert.That(diskWelcomePageObject.State.IsDisplayed, "Yandex disk welcome page isn`t displayed");

            diskWelcomePageObject.ClickOnLoginButton();

            authForm.CompleteAuthByUsername(TestDataReader.LoadTestData().UserCredentials.Login,
                TestDataReader.LoadTestData().UserCredentials.Password);
            Assert.That(diskFolderPageObject.State.WaitForDisplayed(), "Yandex disk folder isn`t displayed");


        }
    }
}