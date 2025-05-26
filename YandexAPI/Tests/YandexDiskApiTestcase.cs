using Framework.PageObjects;

namespace Tests
{
    public class Tests : BaseTest
    {
        [Test]
        public void Test1()
        {
            var diskWelcomePageObject = new DiskWelcomePageObject();

            Assert.That(diskWelcomePageObject.State.IsDisplayed, "Yandex Disk Welcome page isn`t displayed");

            diskWelcomePageObject.ClickOnLoginButton();
        }
    }
}