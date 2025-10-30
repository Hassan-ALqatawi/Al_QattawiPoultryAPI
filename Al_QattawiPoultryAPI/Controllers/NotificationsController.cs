using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Models;
using Al_QattawiPoultryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Al_QattawiPoultryAPI.Controllers
{
    [Route("api/Notifications")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {

        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly NotificationService _notificationService;
        public NotificationsController(AppDbContext context, IConfiguration config, NotificationService notificationService)
        {
            _context = context;
            _config = config;
            _notificationService = notificationService;
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] PushSubscriptionModel subscription)
        {
            if (string.IsNullOrEmpty(subscription.Auth) || string.IsNullOrEmpty(subscription.P256DH))
            {
                throw new ArgumentException("قيم التشفير مفقودة في الاشتراك.");
            }
            // حفظ الاشتراك في قاعدة البيانات
            _context.PushSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("publickey")]
        public IActionResult GetPublicKey()
        {
            var publicKey = _config["Vapid:PublicKey"];
            return Ok(new { publicKey });
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendNotification([FromBody] string message)
        {
            await _notificationService.SendPriceChangeNotification(message);
            return Ok("تم إرسال الإشعارات");
        }
    }
}
