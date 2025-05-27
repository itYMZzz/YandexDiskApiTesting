using Aquality.Selenium.Browsers;
using OpenQA.Selenium;

namespace Framework.Browser
{
    public static class BrowserHandler
    {
        public static void GoToUrl(string url)
        {
            AqualityServices.Browser.GoTo(url);

            if (SettingsManager.BrowserName.Equals("firefox"))
            {
                SetWindowMaximize();
            }
        }

        public static void Quit()
        {
            AqualityServices.Browser.Quit();
        }

        public static WebDriver Driver()
        {
            return AqualityServices.Browser.Driver;
        }

        public static void SetWindowMaximize()
        {
            AqualityServices.Browser.Maximize();
        }
    }
}
