using Al_QattawiPoultryAPI.Data;
using Al_QattawiPoultryAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WebPush;

namespace Al_QattawiPoultryAPI.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;
        private readonly VapidSettings _vapidSettings;
        private readonly VapidDetails _vapidDetails;
        public NotificationService(AppDbContext context, IOptions<VapidSettings> vapidSettings)
        {
            _context = context;
            _vapidSettings = vapidSettings.Value;

            _vapidDetails = new VapidDetails(
            "mailto:admin@example.com", // جهة الاتصال (يجب أن تكون بريدًا صالحًا)
            _vapidSettings.PublicKey,
            _vapidSettings.PrivateKey
        );

        }

        public async Task SendPriceChangeNotification(string newPriceMessage)
        {
            var subscriptions = await _context.PushSubscriptions.ToListAsync();
            foreach (var sub in subscriptions)
            {
                if (sub == null || string.IsNullOrEmpty(sub.Auth) || string.IsNullOrEmpty(sub.P256DH))
                {
                    throw new ArgumentException("الاشتراك غير صالح: قيم التشفير مفقودة.");
                }

                var pushSubscription = new PushSubscription(sub.Endpoint, sub.P256DH, sub.Auth);
                var webPushClient = new WebPushClient();

                Console.WriteLine("Public Key: " + _vapidSettings.PublicKey);
                Console.WriteLine("Private Key: " + _vapidSettings.PrivateKey);

                try
                {

                    await webPushClient.SendNotificationAsync(
                        pushSubscription,
                     JsonConvert.SerializeObject(new
                     {
                         title = "تحديث الأسعار",
                         body = newPriceMessage,
                         url = "https://localhost:7243/chicks"
                     }),
                        new Dictionary<string, Object>
                        {
                            { "vapidDetails", _vapidDetails }
                        }
                    );
                }
                catch (WebPushException ex)
                {
                    // إدارة الأخطاء (مثل اشتراك منتهي الصلاحية)
                    _context.PushSubscriptions.Remove(sub);
                    await _context.SaveChangesAsync();
                }
            }
        }


    }
}
