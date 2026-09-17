#!/usr/bin/env -S dotnet --

#:sdk Microsoft.NET.Sdk.Worker
#:property PublishAot=false

#:package Microsoft.Extensions.Hosting;
#:package Microsoft.Extensions.Http.Resilience
#:package Microsoft.Extensions.ServiceDiscovery;

#:include src/servicedefaults.cs
#:include src/client.cs
#:include src/worker.cs

using System.ComponentModel.DataAnnotations;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<ScraperOptions>()
    .Bind(builder.Configuration.GetSection(ScraperOptions.ConfigurationSectionName));

builder.Services
    .AddSingleton<IValidateOptions<ScraperOptions>, ValidateScraperOptions>();

builder.ConfigureOpenTelemetry();

IHttpClientBuilder httpClientBuilder = builder.Services.AddHttpClient<TracesNtClient>(
    configureClient: static client =>
    {
        client.BaseAddress = new("https://webgate.ec.europa.eu/tracesnt/directory/listing/establishment/");
    });
RateLimiter rateLimiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
{
    TokenLimit = 1,
    TokensPerPeriod = 1,
    ReplenishmentPeriod = TimeSpan.FromSeconds(1),
    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
    QueueLimit = 10,
    AutoReplenishment = true,
});

httpClientBuilder.AddStandardResilienceHandler(options =>
{
    options.RateLimiter.RateLimiter = args => rateLimiter.AcquireAsync(permitCount: 1, args.Context.CancellationToken);
});

builder.Services.AddHostedService<Worker>();

using IHost host = builder.Build();
await host.RunAsync().ConfigureAwait(false);

public sealed class ScraperOptions
{
    public const string ConfigurationSectionName = "Scraper";

    public required HashSet<string> CountryCodes { get; set; } = [];

    [Required]
    public required string OutputFilePath { get; set; }
}

[OptionsValidator]
public partial class ValidateScraperOptions : IValidateOptions<ScraperOptions>
{
}