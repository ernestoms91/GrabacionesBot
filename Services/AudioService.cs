using Telegram.Bot;
using Telegram.Bot.Types;
using TelegramRRelojBot.Configuration;

namespace TelegramRRelojBot.Services;


public class AudioService
{
    private readonly BotOptions _options;
    private readonly List<int> _trackedMessages = new();

    public bool IsSending { get; private set; }

    public AudioService(BotOptions options)
    {
        _options = options;
    }

    public void TrackMessage(int messageId)
    {
        _trackedMessages.Add(messageId);
    }

    public async Task CleanAsync(ITelegramBotClient bot, long chatId, CancellationToken ct)
    {
        foreach (var messageId in _trackedMessages)
        {
            try
            {
                await bot.DeleteMessage(chatId, messageId, cancellationToken: ct);
            }
            catch
            {
                // Ignorar errores al eliminar mensajes
            }
        }
        _trackedMessages.Clear();
    }

    public List<string> GetAudios(
        string year,
        string month,
        string day,
        string hour)
    {
        var path = Path.Combine(
            _options.AudioBasePath,
            year,
            month,
            day);

        if (!Directory.Exists(path))
            return new();

        var pattern = $"{year}-{month}-{day}_{hour}h";

        return Directory.GetFiles(path, "*.mp3")
            .Where(f => Path.GetFileName(f).StartsWith(pattern))
            .ToList();
    }

    public async Task StartSendingAsync(
        ITelegramBotClient bot,
        long chatId,
        List<string> files,
        CancellationToken ct)
    {
        if (IsSending)
            return;

        IsSending = true;

        try
        {
            int i = 1;

            foreach (var file in files)
            {
                await bot.SendMessage(
                    chatId,
                    $"🎧 Enviando audio {i} de {files.Count}",
                    cancellationToken: ct);

                using var fs = File.OpenRead(file);

                await bot.SendAudio(
                    chatId,
                    audio: new InputFileStream(
                        fs,
                        Path.GetFileName(file)),
                    cancellationToken: ct);

                i++;
                await Task.Delay(_options.SendDelayMs, ct);
            }
             await bot.SendMessage(
                    chatId,
                    "✅ Envío completado",
                    cancellationToken: ct);

        }
        finally
        {
            IsSending = false;
        }
    }
}
