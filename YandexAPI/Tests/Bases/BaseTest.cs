using Framework.APIs.YandexApi;
using Framework.Browser;

namespace Tests.Bases
{
    public class BaseTest
    {
        protected YandexApiClient ApiClient;
        
        [SetUp]
        public void Setup()
        {
            BrowserHandler.GoToUrl(SettingsManager.BaseUrl);
            ApiClient = new ();
        }

        [TearDown]
        public void Teardown()
        {
            //ApiClient.Dispose();
            //BrowserHandler.Quit();
        }
    }
}
