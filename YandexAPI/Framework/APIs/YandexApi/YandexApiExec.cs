using Framework.Constants;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.Resources;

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
            var response = client.Put(uploadUrl, filePath);
           
            return response;
        }

        public static RestResponse ChangeFileExtension(string? fileName, string newExtension, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();
            var response = client.Post("resources/", fileName, newExtension);

            return response;
        }

    }
}
