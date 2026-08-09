namespace BaseCore.Hubs
{
    //[SignalRHub]
    public interface IChatHub
    {
        Task SendOffersToUser(string message);
    }
}
