using Aquality.Selenium.Browsers;

namespace Framework.CustomWrappers
{
    public static class CustomLogger
    {
        public static void Info(string message) 
        { 
            AqualityServices.Logger.Info(message);
        }

        public static void Error(string message)
        {
            AqualityServices.Logger.Error(message);
        }
    }
}
