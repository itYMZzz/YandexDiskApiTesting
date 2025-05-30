using Aquality.Selenium.Browsers;
using NUnit.Framework;

namespace Framework.Assertions
{
    public static class CustomAsserts
    {
        public static void That(bool actual, string? message)
        {
            AqualityServices.Logger.Info($"Проверяем что: {message}");
            
            try
            {
                Assert.That(actual, message);
                AqualityServices.Logger.Info($"Проверка прошла успешно: {message} =  {actual}");
            }
            catch (AssertionException ex)
            {
                AqualityServices.Logger.Info($"Проверка провалилась: {message}. Ошибка: {ex.Message}");
                throw new AssertionException($"Проверка провалилась: {message}. Ошибка: {ex.Message}");
            }
        }
    }
}
