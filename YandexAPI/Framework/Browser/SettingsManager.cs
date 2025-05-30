using Aquality.Selenium.Browsers;
using Aquality.Selenium.Core.Configurations;

namespace Framework.Browser
{
    public static class SettingsManager
    {
        private static ISettingsFile Settings => AqualityServices.Get<ISettingsFile>();
        public static string BaseUrl => Settings.GetValue<string>("homePageUrl");
        public static string ApiHost => Settings.GetValue<string>("apiClient");
        public static Dictionary<string, int> Timeouts => Settings.GetValue<Dictionary<string, int>>("timeouts");
        public static int TimeoutScript = Timeouts["timeoutScript"];
        public static int TimeoutApiRequest = Timeouts["timeoutApiRequest"];
        public static string BrowserName => Settings.GetValue<string>("browserName");
    }
}
