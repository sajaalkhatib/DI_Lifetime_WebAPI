using DI_Lifetime_WebAPI.Models;
using System;

namespace DI_Lifetime_WebAPI.Services
{
    public class NotificationService
    {
        private readonly IMessageService _messageService;
        private readonly UserContext _userContext;
        private readonly Guid _id; 

        public NotificationService(IMessageService messageService, UserContext userContext)
        {
            _messageService = messageService;
            _userContext = userContext;
            _id = Guid.NewGuid(); 
            Console.WriteLine($"🧩 NotificationService Created: {_id}");
        }

        public void Notify(string msg)
        {
            Console.WriteLine($"🔔 NotificationService ID: {_id}");
            _messageService.SendMessage($"{_userContext.UserName}: {msg}");
        }
    }
}
