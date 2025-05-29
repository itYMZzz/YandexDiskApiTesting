using Aquality.Selenium.Browsers;
using Framework.Constants;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.Resources;
using System.Text.Json;

namespace Framework.APIs.YandexApi
{
    public class YandexApiExec
    {
        //Здесь мы не передаем имя файла, а просто полный путь до него. remotePath - название файла на ЯДиске
        //Но нужно попробовать отправить запрос без него, по-идее и так в корень должен загрузиться, оставить только название файла!
        public static RestResponse UploadFile(string filePath, string remotePath, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            //Спросить, нормально ли реализовывать получение ссылки таким образом, иначе, нужно будет базовую апи менять, а 
            //оно вроде бы как и не нужно.
            var uploadUrlResponse = client.Get($"/resources/upload?path={Uri.EscapeDataString(remotePath)}&overwrite=true");
            
            var uploadUrl = JObject.Parse(uploadUrlResponse.Content!)["href"]!.ToString();

            //Здесь передаем путь и ссылку.....
            var response = client.PutFile(uploadUrl, filePath);
           
            return response;
        }

        public static RestResponse ChangeFileExtension(string? fileName, string newExtension, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();
            var response = client.Post("resources/", fileName, newExtension);

            return response;
        }

        public static RestResponse GetTrashContent(YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var response = client.Get("trash/resources"); 

            return response;
        }

        public static bool IsFileInTrash(string fileName, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var response = GetTrashContent(client);

            AqualityServices.Logger.Info($"Response status code: {response.StatusCode}");

            if (!response.IsSuccessful)
            {
                throw new Exception($"Ошибка при получении содержимого корзины: {response.StatusCode}, {response.Content}");
            }

            var json = JObject.Parse(response.Content);
            var items = json["_embedded"]?["items"];

            if (items == null)
            {
                AqualityServices.Logger.Info("В корзине нет элементов");
                return false;
            }

            foreach (var item in items)
            {
                //Console.WriteLine($"Файл в корзине - {item}");
                var name = item["name"]?.ToString();
                Console.WriteLine($"Файл в корзине - {name}");
                if (string.Equals(name, fileName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static RestResponse RestoreFileFromTrash(string filePath, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            AqualityServices.Logger.Info("Запускаем шаг для восстановления файла из корзины");
            AqualityServices.Logger.Info("Получаем данные из корзины по всем файлам в ней");
            var trash = GetTrashContent();
            AqualityServices.Logger.Info(trash.StatusCode.ToString() + " Status code запроса");
            AqualityServices.Logger.Info("Парсим json файл");
            var json = JObject.Parse(trash.Content);

            AqualityServices.Logger.Info("Ищем файл с нужным именем среди всех остальных файлов");
            var item = json["_embedded"]?["items"]
                       ?.FirstOrDefault(x => x["name"]?.ToString() == "file.jpg");

            AqualityServices.Logger.Info("Если получили пустое поле то говорим что файла в корзине нет");
            if (item == null)
            {
                Console.WriteLine("Файл ещё не появился в корзине или удалён навсегда");
            }

            AqualityServices.Logger.Info("Получаем путь файла");
            AqualityServices.Logger.Info("Вот что спарсили на предыдущем шаге" + item);
            string originalPath = item["path"]!.ToString().Trim();
            AqualityServices.Logger.Info(originalPath);
            //AqualityServices.Logger.Info("Кодируем путь файла");
            //var cleanedPath = originalPath.Replace("trash:", "");
            //var encodedPath = Uri.EscapeDataString(cleanedPath.StartsWith("/") ? cleanedPath : "/" + cleanedPath);
            //AqualityServices.Logger.Info(encodedPath);

            AqualityServices.Logger.Info("Добавляем параметры для запроса файла");
            var queryParams = new Dictionary<string, string>
            {
                { "path", originalPath }
            };
            AqualityServices.Logger.Info("Отправляем запрос на исполнение");
            return client.Put("trash/resources/restore", queryParams);
        }

        public static RestResponse DeleteFileFromDisk(string fileName, bool isPermanently = false, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();
            //Убрать параметры в отдельный метод
            //Не забыть убрать хардкод. В константы АПИ и т.д.
            var queryParams = new Dictionary<string, string>
            {
                { "permanently", isPermanently.ToString() },
                { "path", "/" + fileName}
            };

            return client.DeleteFile("resources", queryParams);
        }

        public static string GetFileLink(YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var queryParams = new Dictionary<string, string>
            {
                { "path", "/file.jpg" }
            };
            var response = client.Get("resources/download", queryParams);
            AqualityServices.Logger.Info("Status code = " + response.StatusCode);
            string json = response.Content;

            using JsonDocument doc = JsonDocument.Parse(json);
            string href = doc.RootElement.GetProperty("href").GetString();

            return href!;
        }

        //public static RestResponse GetFileInTrashInfo(string fileName, YandexApiClient? client = null)
        //{
        //    //Убрать респонсы в ретерн, пути убрать в константы в отдельный класс для яндекс констант. Подумать что сделать с ?path=/
        //    client ??= new YandexApiClient();

        //    var response = client.Get($"trash/resources?path={fileName}");

        //    return response;
        //}

    }
}
