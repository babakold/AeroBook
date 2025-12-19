namespace NotificationService.API.Models
{
    public sealed class ProcessedMessage
    {
        public Guid Id { get; set; }                // messageId from broker
        public DateTime ProcessedAtUtc { get; set; }
        public string MessageType { get; set; } = default!;
    }
}
