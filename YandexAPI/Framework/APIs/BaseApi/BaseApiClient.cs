using Aquality.Selenium.Browsers;
using Framework.APIs.YandexApi;
using Framework.Constants;
using Framework.Interfaces;
using RestSharp;

namespace Framework.APIs.BaseApi
{
    public abstract class BaseApiClient : IApiClient
    {
        public RestClient Client { get; }

        protected BaseApiClient(string baseUrl, string? oAuthToken = null)
        {
            Client = new RestClient(baseUrl);
            
            if (oAuthToken != null)
            {
                Client.AddDefaultHeader("Authorization", $"OAuth {oAuthToken}");
            }
        }

        public RestResponse Get(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            AqualityServices.Logger.Info($"Отправка GET запроса на {endpoint}");

            return ExecuteRequest(FormRequest(endpoint, Method.Get, queryParams));
        }

        public RestResponse Post(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            AqualityServices.Logger.Info($"Отправка POST запроса на {endpoint}");

            return ExecuteRequest(FormRequest(endpoint, Method.Post, queryParams));
        }

        public RestResponse Put(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            AqualityServices.Logger.Info($"Отправка PUT запроса на {endpoint}");

            //var request = new RestRequest(endpoint, Method.Put);

            //if (queryParams != null)
            //{
            //    foreach (var param in queryParams)
            //    {
            //        request.AddQueryParameter(param.Key, param.Value);
            //    }
            //}

            return ExecuteRequest(FormRequest(endpoint, Method.Put, queryParams));
        }

        public RestResponse PutFile(string endpoint, string filePath, Dictionary<string, string>? queryParams = null)
        {
            AqualityServices.Logger.Info($"PUT файл на {endpoint}, file: {filePath}");

            var request = new RestRequest(endpoint, Method.Put);
           
            request.AddFile(YandexApiConstants.FileTypeParam, filePath);

            return ExecuteRequest(request);
        }

        public RestResponse DeleteFile(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            AqualityServices.Logger.Info($"Отправка Delete запроса на {endpoint}");

            return ExecuteRequest(FormRequest(endpoint, Method.Delete, queryParams));
        }

        private RestRequest FormRequest(
            string endpoint,
            Method method,
            Dictionary<string, string>? queryParams = null)
        {
            var request = new RestRequest(endpoint, method);

            if (queryParams != null)
            {
                foreach (var param in queryParams)
                {
                    request.AddQueryParameter(param.Key, param.Value);
                }
            }

            return request;
        }

        private RestResponse ExecuteRequest(RestRequest request)
        { 
            AqualityServices.Logger.Info($"Выполняем request");

            return Client.Execute(request);
        }

        public void Dispose()
        {
            AqualityServices.Logger.Info("Выключаем Api клиент");

            Client?.Dispose();
        }
    }
}
