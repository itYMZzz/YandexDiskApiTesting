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

        public RestResponse Get(string endpoint)
        {
            AqualityServices.Logger.Info($"Отправка GET запроса на {endpoint}");

            var request = new RestRequest(endpoint, Method.Get);
            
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

        public RestResponse Put(string endpoint, string filePath)
        {
            //Значит здесь, мы не передаем имя файла, а указываем тип что это будеет file (в классе реализаторе яндекс апи
            //И допом получаем ендпоинт куда слать (ссылку получаем через гет, и путь файла на компе
            AqualityServices.Logger.Info($"Отправка PUT запроса на {endpoint} file: {filePath}");

            var request = new RestRequest(endpoint, Method.Put);
            request.AddQueryParameter("overwrite", "true");
            request.AddFile(YandexApiParams.FileTypeParam, filePath);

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
            //string endpoint, 
            //Method method,
            //string? filePath = null,
            //string? fileTypeParam = "file",
            //string? requestBody = null)
        {   //Здесь добавляем FormRequest метод и получаем его именно через форм реквест, как и отправляем
            //var request = new RestRequest(endpoint, method);
            
            //if (requestBody != null)
            //{
            //    request.AddJsonBody(requestBody);
            //}
            //if (filePath != null)
            //{  
            //    request.AddFile(fileTypeParam, filePath);
            //}

            AqualityServices.Logger.Info($"Возвращение ответа на запрос");

            return Client.Execute(request);
        }

        public void Dispose()
        {
            AqualityServices.Logger.Info("Выключаем Api клиент");

            Client?.Dispose();
        }
    }
}
