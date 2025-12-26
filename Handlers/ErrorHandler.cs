using Telegram.Bot;
using Telegram.Bot.Exceptions;

namespace TelegramRRelojBot.Handlers;

public static class ErrorHandler
{
    public static Task Handle(
        ITelegramBotClient bot,
        Exception ex,
        CancellationToken ct)
    {
        var msg = ex is ApiRequestException api
            ? $"Telegram API error {api.ErrorCode}: {api.Message}"
            : ex.ToString();

        Console.WriteLine(msg);
        return Task.CompletedTask;
    }
}
