using Aquality.Selenium.Browsers;
using Framework.CustomWrappers;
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
        private const string UserPersonalTokenVariable = "YANDEX_PRESONAL_TOKEN";

        private static string TestDataPath = PathManager.GetFullPath(TestDataFile, [DataFolder]);

        private static TestData? CurrentTestData;

        public static TestData? LoadTestData()
        {
            try
            {
                if (string.IsNullOrEmpty(TestDataPath))
                {
                    CustomLogger.Error($"Path test data {TestDataPath} not found");
                    throw new Exception($"Path test data {TestDataPath} not found");
                }

                if (CurrentTestData == null)
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var jsonContent = File.ReadAllText(TestDataPath);
                    CurrentTestData = JsonSerializer.Deserialize<TestData>(jsonContent, options);

                    if(string.IsNullOrEmpty(CurrentTestData.UserCredentials.Login))
                    {
                        CurrentTestData.UserCredentials.Login = Environment.GetEnvironmentVariable(UserNameVariable);
                    }
                    if (string.IsNullOrEmpty(CurrentTestData.UserCredentials.Password))
                    {
                        CurrentTestData.UserCredentials.Password = Environment.GetEnvironmentVariable(UserPasswordVariable);
                    }
                    if (string.IsNullOrEmpty(CurrentTestData.UserCredentials.PersonalToken))
                    {
                        CurrentTestData.UserCredentials.PersonalToken = Environment.GetEnvironmentVariable(UserPersonalTokenVariable);
                    }
                }

                return CurrentTestData;
            }
            catch (Exception ex)
            {
                CustomLogger.Error($"Error : {ex.Message}");
                throw new Exception($"Error : {ex.Message}");
            }
        }
    }
}
