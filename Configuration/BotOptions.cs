namespace TelegramRRelojBot.Configuration;

public class BotOptions
{
    public string Token { get; set; } = null!;
    public long AllowedChatId { get; set; }
    public string AudioBasePath { get; set; } = null!;
    public int SendDelayMs { get; set; } = 500;
    public bool UseProxy { get; set; }

    public ProxyOptions Proxy { get; set; } = new();
}

public class ProxyOptions
{
    public string Address { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
