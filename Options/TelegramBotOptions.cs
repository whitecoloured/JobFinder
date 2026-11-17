namespace JobFinder.Options;

public class TelegramBotOptions
{
    public const string Name = "TelegramBot";

    public string BotToken { get; set; } = string.Empty;

    public long ChatId { get; set; } = 0;

    public string TemplateMessage { get; set; } = string.Empty;
}
