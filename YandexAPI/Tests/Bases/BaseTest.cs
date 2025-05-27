using Framework.Browser;

namespace Tests.Bases
{
    public class BaseTest
    {
        [SetUp]
        public void Setup()
        {
            BrowserHandler.GoToUrl(SettingsManager.BaseUrl);
        }

        [TearDown]
        public void Teardown()
        {
            //BrowserHandler.Quit();
        }
    }
}
