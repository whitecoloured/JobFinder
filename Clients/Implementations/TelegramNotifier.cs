using JobFinder.Clients.Interfaces;
using JobFinder.Extensions;
using JobFinder.Models;
using JobFinder.Options;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace JobFinder.Clients.Implementations;

public class TelegramNotifier : ITelegramNotifier
{
    private readonly ITelegramBotClient _telegramBotClient;
    private readonly TelegramBotOptions _telegramBotOptions;

    public TelegramNotifier(ITelegramBotClient telegramBotClient, IOptions<TelegramBotOptions> telegramBotOptions)
    {
        _telegramBotClient = telegramBotClient;
        _telegramBotOptions = telegramBotOptions.Value;
    }

    public async Task SendLatestJobsAsync(List<JobPost> jobs, CancellationToken cancellationToken = default)
    {
        var message = MessageBuilder.BuildMessageFromTemplate(_telegramBotOptions.TemplateMessage, jobs, (job) =>
        [
            ("{title}", job.Title),
            ("{company}", job.Company),
            ("{location}", job.Location),
            ("{seniority}", job.Seniority),
            ("{salary}", job.Salary),
            ("{skills}", job.Skills),
            ("{source}", job.Source),
            ("{posted}", job.PostedAt?.ToString("dd.MM.yyyy HH:mm")),
            ("{url}", job.Url)
        ]);

        await _telegramBotClient.SendMessage(_telegramBotOptions.ChatId, message, ParseMode.Html, cancellationToken: cancellationToken);
    }
}
