using Microsoft.Extensions.Configuration;
using Telegram.Bot;
using Telegram.Bot.Polling;
using TelegramRRelojBot.Configuration;
using TelegramRRelojBot.Handlers;
using TelegramRRelojBot.Infrastructure;
using TelegramRRelojBot.Services;
using System.Threading;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();

var options = config
    .GetSection("Bot")
    .Get<BotOptions>()!;

options.Token =
    Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN")
    ?? options.Token
    ?? throw new Exception("TELEGRAM_BOT_TOKEN no definido");

var bot = TelegramClientFactory.Create(options);

var audioService = new AudioService(options);
var updateHandler = new UpdateHandler(options, audioService);

using var cts = new CancellationTokenSource();

bot.StartReceiving(
    updateHandler.Handle,
    ErrorHandler.Handle,
    new ReceiverOptions
    {
        AllowedUpdates =
        [
            Telegram.Bot.Types.Enums.UpdateType.Message,
            Telegram.Bot.Types.Enums.UpdateType.CallbackQuery
        ]
    },
    cancellationToken: cts.Token
);

Console.WriteLine("Bot en ejecución...");

// Mantener la app viva indefinidamente, hasta que se cancele con Ctrl+C o señal externa
await Task.Delay(Timeout.Infinite, cts.Token);
