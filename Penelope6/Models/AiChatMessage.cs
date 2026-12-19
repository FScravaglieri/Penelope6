namespace Penelope6.Models;

public class AiChatMessage
{
    public string Sender { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsUser { get; set; }
    public string Timestamp { get; set; } = string.Empty;
}
