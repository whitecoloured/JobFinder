using JobFinder;
using JobFinder.Clients;
using JobFinder.Clients.Implementations;
using JobFinder.Clients.Interfaces;
using JobFinder.Constants;
using JobFinder.Data;
using JobFinder.Options;
using JobFinder.Services.Implementations;
using JobFinder.Services.Interfaces;
using JobFinder.Sources.Implementations;
using JobFinder.Sources.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Telegram.Bot;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddScoped<IJobFinderService, JobFinderService>();

builder.Services.AddScoped<JobSourceHttpClient>();

builder.Services.AddScoped<IJobSource, NoFluffJobsSource>();
builder.Services.AddScoped<IJobSource, JustJoinITSource>();
builder.Services.AddScoped<IJobSource, LinkedInSource>();
// builder.Services.AddScoped<IJobSource, PracujPlSource>();

builder.Services.AddHttpClient(JobSourceConstants.NoFluffJobs, client =>
{
    client.BaseAddress = new Uri("https://nofluffjobs.com/api/search/posting");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient(JobSourceConstants.JustJoinIT, client =>
{
    client.BaseAddress = new Uri("https://justjoin.it/api/candidate-api/offers");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpClient(JobSourceConstants.LinkedIn, client =>
{
    client.BaseAddress = new Uri("https://www.linkedin.com/jobs-guest/jobs/api/seeMoreJobPostings/search");
    client.Timeout = TimeSpan.FromSeconds(30);
    // LinkedIn tends to reject requests without a browser-like User-Agent
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
});

// builder.Services.AddHttpClient(JobSource.PracujPl, client =>
// {
//     client.BaseAddress = new Uri("https://www.pracuj.pl/praca/");
//     client.Timeout = TimeSpan.FromSeconds(30);
//     client.DefaultRequestHeaders.UserAgent.ParseAdd(
//         "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36");
//     client.DefaultRequestHeaders.Accept.ParseAdd(
//         "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
//     client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("pl-PL,pl;q=0.9,en;q=0.8");
// })
// .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
// {
//     AutomaticDecompression = DecompressionMethods.All
// });

builder.Services.AddDbContext<JobFinderContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("JobFinderDB")));

builder.Services.Configure<TelegramBotOptions>(builder.Configuration.GetSection(TelegramBotOptions.Name));

builder.Services.AddSingleton<ITelegramBotClient>(sp =>
{
    var options = sp.GetRequiredService<IOptions<TelegramBotOptions>>().Value;
    return new TelegramBotClient(options.BotToken);
});

builder.Services.AddScoped<ITelegramNotifier, TelegramNotifier>();

var host = builder.Build();

await using (var scope = host.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<JobFinderContext>();
    await dbContext.Database.MigrateAsync();
}

host.Run();
