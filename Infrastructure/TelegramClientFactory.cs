using System.Net;
using Telegram.Bot;
using TelegramRRelojBot.Configuration;

namespace TelegramRRelojBot.Infrastructure;

public static class TelegramClientFactory
{
    public static ITelegramBotClient Create(BotOptions options)
    {
        HttpClient client;

        if (options.UseProxy)
        {
            var proxy = new WebProxy(options.Proxy.Address)
            {
                Credentials = new NetworkCredential(
                    options.Proxy.Username,
                    options.Proxy.Password)
            };

            client = new HttpClient(new HttpClientHandler
            {
                Proxy = proxy,
                UseProxy = true
            });
        }
        else
        {
            client = new HttpClient();
        }

        client.Timeout = TimeSpan.FromMinutes(5);
        return new TelegramBotClient(options.Token, client);
    }
}
