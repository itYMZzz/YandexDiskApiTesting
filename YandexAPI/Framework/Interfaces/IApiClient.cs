using RestSharp;

namespace Framework.Interfaces
{
    public interface IApiClient
    {
        RestClient Client { get; }
    }
}
