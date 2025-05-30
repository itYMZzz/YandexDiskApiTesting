using Aquality.Selenium.Browsers;

namespace Framework.Browser
{
    public class TabsManager
    {
        public static void SwitchToLastTab()
        {
            AqualityServices.Browser.Tabs().SwitchToLast();
        }

        public static void SwitchToPreviousTab()
        {
            var tabs = AqualityServices.Browser.Driver.WindowHandles;
            var currentIndex = tabs.IndexOf(AqualityServices.Browser.Driver.CurrentWindowHandle);

            if (currentIndex > 0)
            {
                AqualityServices.Browser.Driver.SwitchTo().Window(tabs[currentIndex - 1]);
            }
            else
            {
                throw new InvalidOperationException("Предыдущей вкладки не существует.");
            }
        }

        public static void CloseTab()
        {
            AqualityServices.Browser.Tabs().Close();
        }
    }
}
