using Telegram.Bot.Types.ReplyMarkups;

namespace TelegramRRelojBot.Services;

public static class KeyboardFactory
{
    public static InlineKeyboardMarkup Year()
    {
        var currentYear = DateTime.Now.Year;

        var buttons = Enumerable.Range(currentYear - 3, 4)
            .Select(y =>
                InlineKeyboardButton.WithCallbackData(
                    y.ToString(), $"year:{y}"))
            .ToArray();

        return new InlineKeyboardMarkup(buttons);
    }

    public static InlineKeyboardMarkup Month(string year)
    {
        return new InlineKeyboardMarkup(
            Enumerable.Range(1, 12)
                .Select(m =>
                    InlineKeyboardButton.WithCallbackData(
                        $"{m:D2}", $"month:{year}:{m:D2}"))
                .Chunk(4)
                .Select(r => r.ToArray()));
    }

    public static InlineKeyboardMarkup Day(string year, string month)
    {
        var days = DateTime.DaysInMonth(
            int.Parse(year),
            int.Parse(month));

        return new InlineKeyboardMarkup(
            Enumerable.Range(1, days)
                .Select(d =>
                    InlineKeyboardButton.WithCallbackData(
                        $"{d:D2}", $"day:{year}:{month}:{d:D2}"))
                .Chunk(7)
                .Select(r => r.ToArray()));
    }

    public static InlineKeyboardMarkup Hour(
        string year, string month, string day)
    {
        var buttons = Enumerable.Range(0, 24)
            .Select(h =>
            {
                var hour12 = h % 12;
                var ampm = h < 12 ? "AM" : "PM";
                var display = $"{(hour12 == 0 ? 12 : hour12):D2} {ampm}";

                return InlineKeyboardButton.WithCallbackData(
                    display, $"hour:{year}:{month}:{day}:{h:D2}");
            });

        return new InlineKeyboardMarkup(
            buttons.Chunk(4).Select(r => r.ToArray()));
    }

    // ✅ Teclado inicial
public static ReplyKeyboardMarkup Start()
{
    return new ReplyKeyboardMarkup(
        new[]
        {
            new KeyboardButton[]
            {
                new("🟢 Comenzar")
            }
        })
    {
        ResizeKeyboard = true,
        OneTimeKeyboard = false
    };
}
}
