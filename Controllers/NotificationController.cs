using Microsoft.AspNetCore.Mvc;
using DI_Lifetime_WebAPI.Models;
using DI_Lifetime_WebAPI.Services;

namespace DI_Lifetime_WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly UserContext _context;
        private readonly NotificationService _notification;

        public NotificationController(UserContext context, NotificationService notification)
        {
            _context = context;
            _notification = notification;
        }

        [HttpGet("send")]
        public IActionResult Send()
        {
            _context.UserName = "Saja";
            _notification.Notify("Welcome to DI & Lifetimes demo!");
            return Ok("Message sent — check the console!");
        }
    }
}
