using Aquality.Selenium.Browsers;
using Framework.Models;
using System.Text.Json;

namespace Framework.Utils
{
    public class TestDataReader
    {
        private const string DataFolder = "Data";
        private const string TestDataFile = "TestData.json";
        private const string UserNameVariable = "YANDEX_LOGIN";
        private const string UserPasswordVariable = "YANDEX_PASSWORD";

        private static string TestDataPath = PathManager.GetFullPath(TestDataFile, [DataFolder]);

        private static TestData? CurrentTestData;

        public static TestData? LoadTestData()
        {
            try
            {
                if (string.IsNullOrEmpty(TestDataPath))
                {
                    AqualityServices.Logger.Error($"Path test data {TestDataPath} not found");
                    throw new Exception($"Path test data {TestDataPath} not found");
                }

                if (CurrentTestData == null)
                {
                    JsonSerializerOptions options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    string jsonContent = File.ReadAllText(TestDataPath);
                    CurrentTestData = JsonSerializer.Deserialize<TestData>(jsonContent, options);
                    if(string.IsNullOrEmpty(CurrentTestData.UserCredentials.Login))
                    {
                        CurrentTestData.UserCredentials.Login = Environment.GetEnvironmentVariable(UserNameVariable);
                    }
                    if (string.IsNullOrEmpty(CurrentTestData.UserCredentials.Password))
                    {
                        CurrentTestData.UserCredentials.Password = Environment.GetEnvironmentVariable(UserPasswordVariable);
                    }
                }

                return CurrentTestData;
            }
            catch (Exception ex)
            {
                AqualityServices.Logger.Error($"Error : {ex.Message}");
                return null;
            }
        }
    }
}
