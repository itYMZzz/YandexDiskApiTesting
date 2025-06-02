using Aquality.Selenium.Browsers;
using Framework.CustomWrappers;

namespace Framework.Browser
{
    public class TabsManager
    {
        public static void SwitchToLastTab()
        {
            CustomLogger.Info("Переключаем на последнюю вкладку");

            AqualityServices.Browser.Tabs().SwitchToLast();
        }

        public static void CloseTab()
        {
            CustomLogger.Info("Закрываем текущую вкладку");

            AqualityServices.Browser.Tabs().Close();
        }
    }
}
