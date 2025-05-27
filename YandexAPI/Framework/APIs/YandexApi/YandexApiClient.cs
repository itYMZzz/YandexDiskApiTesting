using Framework.APIs.BaseApi;
using Framework.Browser;
using Framework.Utils;

namespace Framework.APIs.YandexApi
{
    public class YandexApiClient : BaseApiClient
    {
        public YandexApiClient() : base(SettingsManager.ApiHost, TestDataReader.LoadTestData().UserCredentials.PersonalToken) { }
    }
}
