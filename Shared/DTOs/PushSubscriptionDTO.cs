namespace Shared.DTOs
{
    public record PushSubscriptionDTO(string Endpoint,
                                   string P256Dh,
                                   string Auth);
}
