namespace Al_QattawiPoultryAPI.Extentions
{
    public static class PushSubscriptionExtensions
    {
        public static Lib.Net.Http.WebPush.PushSubscription ToWebPushSubscription(this Models.PushSubscriptionModel sub)
       => new Lib.Net.Http.WebPush.PushSubscription
       {
           Endpoint = sub.Endpoint,
           Keys = new Dictionary<string, string>
           {
               ["p256dh"] = sub.P256DH,
               ["auth"] = sub.Auth
           }
       };
    }
}
