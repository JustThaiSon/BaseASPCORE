using System.Text;
using HailouAICore.Helpers.Utils.Interfaces;

namespace HailouAICore.Helpers.Utils
{
    public class CallApiUtil : ICallApiUtils
    {
        public HttpRequestMessage CallApi(string url, string apiKey, string requestBody)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(url),
                Headers =
                {
                    { "accept", "application/json" },
                    { "x-api-key", apiKey},
                },
                Content = new StringContent(requestBody, Encoding.UTF8, "application/json")
            };
            return request;
        }
    }
}
