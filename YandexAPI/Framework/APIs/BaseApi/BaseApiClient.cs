using Aquality.Selenium.Browsers;
using Framework.APIs.YandexApi;
using Framework.Constants;
using Framework.Interfaces;
using OpenQA.Selenium.BiDi.Modules.Script;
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

            var request = new RestRequest(endpoint, Method.Get);

            if (queryParams != null)
            {
                foreach (var param in queryParams)
                {
                    request.AddQueryParameter(param.Key, param.Value);
                }
            }

            return ExecuteRequest(request);
        }

        public RestResponse Post(string endpoint, string fileName, string newExtension, string requestBody = null)
        {
            AqualityServices.Logger.Info($"Отправка POST запроса на {endpoint} requset body: {requestBody}");

            var request = new RestRequest(YandexApiParams.RenameFileParam, Method.Post);

            request.AddQueryParameter(YandexApiParams.DiskFilePathParam, fileName);
            request.AddQueryParameter(YandexApiParams.DiskNewFilePathParam, Path.ChangeExtension(fileName, FilesExtensions.JpgImageExtension));
            request.AddQueryParameter("overwrite", "true");

            return ExecuteRequest(request);
        }

        public RestResponse Put(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            AqualityServices.Logger.Info($"Отправка PUT запроса на {endpoint}");

            var request = new RestRequest(endpoint, Method.Put);

            if (queryParams != null)
            {
                foreach (var param in queryParams)
                {
                    request.AddQueryParameter(param.Key, param.Value);
                }
            }

            return ExecuteRequest(request);
        }

        public RestResponse PutFile(string endpoint, string filePath)
        {
            AqualityServices.Logger.Info($"PUT файл на {endpoint}, file: {filePath}");

            var request = new RestRequest(endpoint, Method.Put);
            request.AddQueryParameter("overwrite", "true");
            request.AddFile(YandexApiParams.FileTypeParam, filePath);

            return ExecuteRequest(request);
        }

        public RestResponse DeleteFile(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            AqualityServices.Logger.Info($"Отправка Delete запроса на {endpoint}");

            var request = new RestRequest(endpoint, Method.Delete);

            if (queryParams != null)
            {
                foreach (var param in queryParams)
                {
                    request.AddQueryParameter(param.Key, param.Value);
                }
            }

            return ExecuteRequest(request);
        }

        private RestRequest FormRequest(
            Method method, 
            string resource,
            string? requestBody = null,
            string? filePath = null)
        {
            RestRequest? request = null;

            if (method == Method.Get)
            {
                request = new RestRequest(resource, method);
            }
            if(method == Method.Put)
            {
                request = new RestRequest(resource, method);
                request.AddFile(YandexApiParams.FileTypeParam, filePath);
            }
            if(method == Method.Post)
            {
                request = new RestRequest(resource, method);
                request.AddQueryParameter(YandexApiParams.DiskFilePathParam, filePath);
                request.AddQueryParameter(YandexApiParams.DiskNewFilePathParam, Path.ChangeExtension(filePath, FilesExtensions.JpgImageExtension));
                request.AddQueryParameter("overwrite", "true");
                if (requestBody != null)
                {
                    request.AddJsonBody(requestBody);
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
