using Framework.Browser;

namespace Tests.Bases
{
    public class BaseTest
    {
        [SetUp]
        public void Setup()
        {
            BrowserHandler.GoToUrl(SettingsManager.BaseUrl);

            if (SettingsManager.BrowserName.Equals("firefox"))
            {
                BrowserHandler.SetWindowMaximize();
            }
        }

        [TearDown]
        public void Teardown()
        {
            //BrowserHandler.Quit();
        }
    }
}
