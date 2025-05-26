using Aquality.Selenium.Browsers;
using Framework.Browser;
using RestSharp;

namespace Framework.BaseApi
{
    public class ApiClient
    {
        public static RestResponse Get(string endpoint)
        {
            AqualityServices.Logger.Info($"Отправка GET запроса на {endpoint}");

            return ExecuteRequest(endpoint, Method.Get);
        }

        public static RestResponse Post(string endpoint, string requestBody)
        {
            AqualityServices.Logger.Info($"Отправка POST запроса на {endpoint} requset body: {requestBody}");

            return ExecuteRequest(endpoint, Method.Post, requestBody);
        }

        private static RestResponse ExecuteRequest(string endpoint, Method method, string? requestBody = null)
        {
            string? baseUrl = SettingsManager.ApiHost;

            RestClient client = new RestClient(baseUrl);

            RestRequest request = new RestRequest(endpoint, method);

            if (requestBody != null)
            {
                request.AddJsonBody(requestBody);
            }
            
            AqualityServices.Logger.Info($"Возвращение ответа на запрос");

            return client.Execute(request);
        }
    }
}
