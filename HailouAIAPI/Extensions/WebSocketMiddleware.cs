using AutoMapper;
using HailouAICore.Helpers.Utils.Interfaces;
namespace Streamie.Extensions
{
    public class WebSocketMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebSocketManager _webSocketManager;
        private readonly IMapper _mapper;
        //private readonly PlayerPrivateChatService _playerPrivateChatService;

        public WebSocketMiddleware(RequestDelegate next, IWebSocketManager webSocketManager)
        {
            _next = next;
            _webSocketManager = webSocketManager;
        }



        public async Task InvokeAsync(HttpContext context)
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                var token = context.Request.Query["access_token"].ToString();
                var utilsServices = context.RequestServices.GetService<ITokenUtils>();

                long? userId = utilsServices.ValidateToken(token);
                if (userId == null)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                //var displayName = GetDisplayNameById(userId.Value);
                using var webSocket = await context.WebSockets.AcceptWebSocketAsync();

                // Options URL handler
                switch (context.Request.Path)
                {


                    default:
                        {
                            break;
                        }
                }

            }
            else
            {
                await _next(context);
            }
        }

        //private string GetDisplayNameById(long id)
        //{
        //    var playerProfile = _livestreamDAO.GetUserProfile(id, out int resProfile);
        //    if (playerProfile == null)
        //    {
        //        return "empty";
        //    }
        //    return playerProfile.DisplayName;
        //}
    }

}