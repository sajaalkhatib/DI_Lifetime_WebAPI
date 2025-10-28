namespace DI_Lifetime_WebAPI.Services
{
    public class EmailService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"📧 EmailService: {message}");
        }
    }
}
