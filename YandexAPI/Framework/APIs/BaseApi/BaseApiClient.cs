using Aquality.Selenium.Browsers;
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

        public RestResponse Get(string endpoint)
        {
            AqualityServices.Logger.Info($"Отправка GET запроса на {endpoint}");

            return ExecuteRequest(endpoint, Method.Get);
        }

        public RestResponse Post(string endpoint, string requestBody)
        {
            AqualityServices.Logger.Info($"Отправка POST запроса на {endpoint} requset body: {requestBody}");

            return ExecuteRequest(endpoint, Method.Post, requestBody);
        }

        public RestResponse Put(string endpoint, string fileName, string filePath)
        {
            //Значит здесь, мы не передаем имя файла, а указываем тип что это будеет file (в классе реализаторе яндекс апи
            //И допом получаем ендпоинт куда слать (ссылку получаем через гет, и путь файла на компе
            AqualityServices.Logger.Info($"Отправка PUT запроса на {endpoint} file: {filePath+fileName}");

            return ExecuteRequest(endpoint, Method.Put, fileName, filePath);
        }

        private RestResponse ExecuteRequest(
            string endpoint, 
            Method method,
            string? fileName = null,
            string? filePath = null,
            string? requestBody = null)
        {
            var request = new RestRequest(endpoint, method);
            
            if (requestBody != null)
            {
                request.AddJsonBody(requestBody);
            }
            if (fileName != null && filePath != null)
            {  //Параметр file означает для сервера что ему прийдет файл. На многих сайтах это стандартизированный запрос на добавление!!
               //Второй параметр - полный путь к файлу, а не просто папка где он находится, а ищется по названию первого параметра. Окак
                request.AddFile("file", filePath+fileName);
            }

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
