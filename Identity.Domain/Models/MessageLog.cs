namespace Identity.Domain.Models;

public class MessageLog
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
}
