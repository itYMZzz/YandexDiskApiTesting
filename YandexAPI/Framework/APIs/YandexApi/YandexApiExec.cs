using Framework.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.Text.Json;

namespace Framework.APIs.YandexApi
{
    public class YandexApiExec
    {
        public static RestResponse UploadFile(string filePath, string newFilePath, YandexApiClient? client = null, bool isOverwrite = true)
        {
            client ??= new YandexApiClient();

            var uploadUrl = GetUploadLink(newFilePath, client, isOverwrite);

            return client.PutFile(uploadUrl, filePath);
        }

        public static string? GetUploadLink(string? newFilePath, YandexApiClient? client = null, bool isOverwrite = true)
        {
            client ??= new YandexApiClient();

            var queryParams = new Dictionary<string?, string?>
            {
                { YandexApiConstants.PathParam, newFilePath },
                { YandexApiConstants.OverwriteParam, isOverwrite.ToString() }
            };

            var response = client.Get(YandexApiEndpoints.ResourcesUploadEndpoint, queryParams);

            return JObject.Parse(response.Content!)[YandexApiConstants.HrefLinkParam]!.ToString();
        }

        public static RestResponse ChangeFileExtension(string? fileName, string newExtension, YandexApiClient? client = null, bool isOverwrite = true)
        {
            client ??= new YandexApiClient();
            
            var queryParams = new Dictionary<string, string>
            {
                {YandexApiConstants.FromParam, fileName},
                {YandexApiConstants.PathParam, Path.ChangeExtension(fileName, newExtension)},
                {YandexApiConstants.OverwriteParam, isOverwrite.ToString() }
            };
            var response = client.Post(YandexApiEndpoints.MoveFileEndpoint, queryParams);
            
            return response;
        }

        public static RestResponse GetTrashContent(YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var response = client.Get(YandexApiEndpoints.TrashResourcesEndpoint); 

            return response;
        }

        public static bool IsFileInTrash(string fileName, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var response = GetTrashContent(client);

            if (!response.IsSuccessful)
            {
                throw new Exception($"Ошибка при получении содержимого корзины: {response.StatusCode}, {response.Content}");
            }

            var contentModel = JsonConvert.DeserializeObject<TrashContent>(response.Content);

            var Embedded = contentModel.Embedded;

            foreach (var item in Embedded.Items)
            {
                if (string.Equals(item.Name, fileName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public static RestResponse RestoreFileFromTrash(string fileName, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var trash = GetTrashContent();

            var contentModel = JsonConvert.DeserializeObject<TrashContent>(trash.Content);

            var item = contentModel.Embedded.Items?.FirstOrDefault(file => file.Name?.ToString() == fileName);

            string originalPath = item.Path!.ToString().Trim();

            var queryParams = new Dictionary<string, string>
            {
                { YandexApiConstants.PathParam, originalPath }
            };

            return client.Put(YandexApiEndpoints.RestoreTrashFileEndpoint, queryParams);
        }

        public static RestResponse DeleteFileFromDisk(string fileName, bool isPermanently = false, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var queryParams = new Dictionary<string, string>
            {
                { YandexApiConstants.PermanentlyParam, isPermanently.ToString() },
                { YandexApiConstants.PathParam,  fileName}
            };

            return client.Delete(YandexApiEndpoints.ResourcesEndpoint, queryParams);
        }

        public static string GetFileLink(string fileName, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var queryParams = new Dictionary<string, string>
            {
                { YandexApiConstants.PathParam, fileName }
            };
            var response = client.Get(YandexApiEndpoints.DonwloadEndpoint, queryParams);

            string json = response.Content;

            using JsonDocument doc = JsonDocument.Parse(json);
            string href = doc.RootElement.GetProperty(YandexApiConstants.HrefLinkParam).GetString();

            return href!;
        }
    }
}
