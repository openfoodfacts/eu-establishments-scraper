#!/usr/bin/env dotnet
#:include csv.cs

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using Csv;

internal sealed class Worker(ILogger<Worker> logger, IOptions<ScraperOptions> options, TracesNtClient api) : BackgroundService
{
    private static readonly string[] s_csvHeader = [nameof(CsvRecord.CountryCode), nameof(CsvRecord.ClassificationSectionCode), nameof(CsvRecord.ApprovalNumber), nameof(CsvRecord.Name), nameof(CsvRecord.Street), nameof(CsvRecord.PostalCode), nameof(CsvRecord.City)];

    [RequiresUnreferencedCode("Calls TracesNtClient.GetEstablishmentListingsAsync(String, CancellationToken)")]
    [RequiresDynamicCode("Calls TracesNtClient.GetEstablishmentListingsAsync(String, CancellationToken)")]
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Starting to process establishment listings");

        using FileStream fileStream = new(options.Value.OutputFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
        using StreamWriter fileWriter = new(fileStream);

        var records = GetRecordsForAllCountriesAsync(stoppingToken);
        await CsvWriter.WriteAsync(writer: fileWriter, headers: s_csvHeader, lines: records, cancellationToken: stoppingToken).ConfigureAwait(false);

        logger.LogInformation("Finished processing all establishments.");

        await fileWriter.FlushAsync(stoppingToken).ConfigureAwait(false);
        logger.LogInformation("CSV content generated at: {OutputFilePath}", options.Value.OutputFilePath);
    }

    private async IAsyncEnumerable<string[]> GetRecordsForAllCountriesAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var countryCodes = options.Value.CountryCodes;
        var countryCodesDefined = countryCodes.Any();

        foreach (var region in CultureInfo.GetCultures(CultureTypes.SpecificCultures).Select(c => new RegionInfo(c.Name)).Select(r => r.TwoLetterISORegionName).Distinct().OrderBy(r => r))
        {
            if (countryCodesDefined && !countryCodes.Contains(region))
            {
                continue;
            }

            if (region.Length != 2)
            {
                continue;
            }

            await foreach (var record in GetRecordsForCountryAsync(region, cancellationToken).ConfigureAwait(false))
            {
                yield return record;
            }
        }
    }

    private async IAsyncEnumerable<string[]> GetRecordsForCountryAsync(string countryCode, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting to process establishment listings for country: {CountryCode}", countryCode);

        var records = GetRecordsFromEstablishmentListingsAsync(countryCode, cancellationToken);
        await foreach (var record in records.ConfigureAwait(false))
        {
            yield return new string[]
            {
                record.CountryCode,
                record.ClassificationSectionCode,
                record.ApprovalNumber,
                record.Name,
                record.Street,
                record.PostalCode,
                record.City
            };
        }

        logger.LogInformation("Finished processing all establishments for country: {CountryCode}", countryCode);
    }

    [RequiresUnreferencedCode("Calls TracesNtClient.GetEstablishmentListingsAsync(String, CancellationToken)")]
    [RequiresDynamicCode("Calls TracesNtClient.GetEstablishmentListingsAsync(String, CancellationToken)")]
    private async IAsyncEnumerable<CsvRecord> GetRecordsFromEstablishmentListingsAsync(string countryCode, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var listings = api.GetEstablishmentListingsAsync(countryCode, cancellationToken);
        await foreach (var listing in listings.ConfigureAwait(false))
        {
            if (listing is null)
            {
                continue;
            }

            const int limit = 1000;
            var offset = 0;

            var currentPage = 0;
            do
            {
                offset += currentPage;
                currentPage = 0;
                var establishments = api.GetEstablishmentsAsync(countryCode, listing.ClassificationSectionId.Code, max: limit, offset: offset, cancellationToken: cancellationToken);
                await foreach (var establishment in establishments.ConfigureAwait(false))
                {
                    ++currentPage;
                    if (establishment is null)
                    {
                        continue;
                    }

                    yield return new CsvRecord(
                        countryCode,
                        listing.ClassificationSectionId.Code,
                        establishment.ApprovalNumber,
                        establishment.OperatorName,
                        establishment.Street,
                        establishment.CityReference.PostalCode ?? string.Empty,
                        establishment.CityReference.Name
                    );
                }
            } while (currentPage == limit);
        }
    }
}
