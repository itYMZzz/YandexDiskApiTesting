using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Elements.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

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

        public static void DragAndDropElement(IElement source, IElement target)
        {
            var actions = new Actions(AqualityServices.Browser.Driver);

            actions
                .ClickAndHold(source.GetElement())
                .MoveToElement(target.GetElement())
                .Release()
                .Build()
                .Perform();
        }

        public static void RefreshPage()
        {
            AqualityServices.Browser.Refresh();
        }
    }
}
