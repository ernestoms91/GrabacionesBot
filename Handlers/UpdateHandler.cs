using Telegram.Bot;
using Telegram.Bot.Types;
using TelegramRRelojBot.Configuration;
using TelegramRRelojBot.Services;

namespace TelegramRRelojBot.Handlers;

public class UpdateHandler
{
    private readonly BotOptions _options;
    private readonly AudioService _audio;

    public UpdateHandler(BotOptions options, AudioService audio)
    {
        _options = options;
        _audio = audio;
    }

    public async Task Handle(
        ITelegramBotClient bot,
        Update update,
        CancellationToken ct)
    {
        var chatId =
            update.Message?.Chat.Id ??
            update.CallbackQuery?.Message?.Chat.Id;

        if (chatId != _options.AllowedChatId)
            return;

        /* -------------------------------------------------
         * 🔒 BLOQUEO: si se están enviando audios
         * -------------------------------------------------*/
        if (_audio.IsSending)
{
    if (update.CallbackQuery != null)
    {
        await bot.AnswerCallbackQuery(
            update.CallbackQuery.Id,
            "⏳ Espere, se están enviando audios…",
            cancellationToken: ct);
    }
    else if (update.Message != null)
    {
        await bot.SendMessage(
            chatId!.Value,
            "⏳ Se están enviando audios. Espere a que finalice.",
            cancellationToken: ct);
    }

    return;
}


        /* -------------------------------------------------
         * 🟢 MOSTRAR BOTÓN COMENZAR
         * (cualquier mensaje inicial)
         * -------------------------------------------------*/
        if (update.Message != null &&
            update.Message.Text != null &&
            update.Message.Text != "/start" &&
            update.Message.Text != "🟢 Comenzar")
        {
            await bot.SendMessage(
                chatId!.Value,
                "👋 Bienvenido\nPulsa 🟢 Comenzar para iniciar",
                replyMarkup: KeyboardFactory.Start(),
                cancellationToken: ct);
            return;
        }

        /* -------------------------------------------------
         * 🟢 START / COMENZAR
         * -------------------------------------------------*/
        if (update.Message?.Text == "/start" ||
            update.Message?.Text == "🟢 Comenzar")
        {
            await bot.SendMessage(
                chatId!.Value,
                "Selecciona un año:",
                replyMarkup: KeyboardFactory.Year(),
                cancellationToken: ct);
            return;
        }

        if (update.CallbackQuery == null)
            return;

        await bot.AnswerCallbackQuery(
            update.CallbackQuery.Id,
            cancellationToken: ct);

        var parts = update.CallbackQuery.Data!.Split(':');

        /* -------------------------------------------------
         * 📅 AÑO
         * -------------------------------------------------*/
        if (parts[0] == "year")
        {
            await bot.SendMessage(
                chatId!.Value,
                $"📅 {parts[1]} > Selecciona un mes:",
                replyMarkup: KeyboardFactory.Month(parts[1]),
                cancellationToken: ct);
            return;
        }

        /* -------------------------------------------------
         * 📅 MES
         * -------------------------------------------------*/
        if (parts[0] == "month")
        {
            await bot.SendMessage(
                chatId!.Value,
                $"📅 {parts[1]} > {parts[2]} > Selecciona un día:",
                replyMarkup: KeyboardFactory.Day(parts[1], parts[2]),
                cancellationToken: ct);
            return;
        }

        /* -------------------------------------------------
         * 📅 DÍA
         * -------------------------------------------------*/
        if (parts[0] == "day")
        {
            await bot.SendMessage(
                chatId!.Value,
                $"📅 {parts[1]} > {parts[2]} > {parts[3]} > Selecciona una hora:",
                replyMarkup: KeyboardFactory.Hour(
                    parts[1],
                    parts[2],
                    parts[3]),
                cancellationToken: ct);
            return;
        }

        /* -------------------------------------------------
         * 🕒 HORA → ENVÍO DE AUDIOS
         * -------------------------------------------------*/
        if (parts[0] == "hour")
        {
            var files = _audio.GetAudios(
                parts[1],
                parts[2],
                parts[3],
                parts[4]);

            if (!files.Any())
            {
                await bot.SendMessage(
                    chatId!.Value,
                    $"❌ No se encontraron audios. ({parts[3]}/{parts[2]}/{parts[1]} {parts[4]}h)",
                    cancellationToken: ct);
                return;
            }

            await bot.SendMessage(
                chatId!.Value,
                $"▶️ Iniciando envío de {files.Count} audios…\n⏳ No toque nada hasta finalizar.",
                cancellationToken: ct);

            _ = _audio.StartSendingAsync(
                bot,
                chatId.Value,
                files,
                ct);
        }
    }
}
