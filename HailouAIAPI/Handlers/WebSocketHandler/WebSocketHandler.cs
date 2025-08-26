namespace Streamie.Handlers
{
    using global::HailouAICore.Helpers.Utils;
    using Newtonsoft.Json;
    using System.Net.WebSockets;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;

    namespace Streamie.Handler
    {
        public class WebSocketHandler
        {
            private readonly WebSocket _webSocket;

            public WebSocketHandler(WebSocket webSocket)
            {
                _webSocket = webSocket;
            }

            public virtual async Task HandleConnection()
            {
                var buffer = new byte[1024 * 4];

                while (_webSocket.State == WebSocketState.Open)
                {
                    var result = await _webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Connection closed by the client", CancellationToken.None);
                    }
                    else if (result.MessageType == WebSocketMessageType.Text)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);

                        await HandleMessage(message);
                    }
                }
            }

            public virtual async Task HandleMessage(string message)
            {
                try
                {
                    var person = JsonConvert.DeserializeObject<CommonMessage<Person>>(message);

                    var name = person.Data.Name;
                    var age = person.Data.Age;

                    Console.WriteLine($"Received name: {name}, age: {age}");

                    var messageSend = new CommonMessage<string>();
                    messageSend.MessageId = person.MessageId;
                    messageSend.Data = $"{name}, {age} tuổi";

                    var responseMessage = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(messageSend));
                    await _webSocket.SendAsync(
                        new ArraySegment<byte>(responseMessage),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception: " + ex.Message);
                }
            }
        }
        public class Person
        {
            [JsonProperty("n")]
            public string Name { get; set; }
            [JsonProperty("a")]
            public int Age { get; set; }
        }
    }

}
