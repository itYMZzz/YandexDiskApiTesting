using Newtonsoft.Json.Linq;
using RestSharp;

namespace Framework.APIs.YandexApi
{
    public class YandexApiExec
    {
        public static RestResponse UploadFile(string fileName, string filePath, string remotePath, YandexApiClient? client = null)
        {
            client ??= new YandexApiClient();

            var uploadUrlResponse = client.Get($"/resources/upload?path={Uri.EscapeDataString(remotePath)}&overwrite=true");
            //{Uri.EscapeDataString(remotePath)}
            var uploadUrl = JObject.Parse(uploadUrlResponse.Content!)["href"]!.ToString();

            var response = client.Put(uploadUrl, fileName, filePath);
            
            
            //var uploadClient = new RestClient();
            //var request = new RestRequest(uploadUrl, Method.Put);
            //request.AddFile(fileName, filePath);

            //uploadClient.Execute(request);
            return response;
        }
    }
}
