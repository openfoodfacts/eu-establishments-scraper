#:include records.cs

using System.Diagnostics.CodeAnalysis;

internal sealed class TracesNtClient(HttpClient client)
{
    [RequiresUnreferencedCode("Calls System.Net.Http.Json.HttpClientJsonExtensions.GetFromJsonAsAsyncEnumerable<TValue>(String, CancellationToken)")]
    [RequiresDynamicCode("Calls System.Net.Http.Json.HttpClientJsonExtensions.GetFromJsonAsAsyncEnumerable<TValue>(String, CancellationToken)")]
    public IAsyncEnumerable<EstablishmentListing?> GetEstablishmentListingsAsync(string countryCode, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(countryCode);

        return client.GetFromJsonAsAsyncEnumerable<EstablishmentListing>($"publication?countryCode={Uri.EscapeDataString(countryCode)}", cancellationToken);
    }

    [RequiresUnreferencedCode("Calls System.Net.Http.Json.HttpClientJsonExtensions.GetFromJsonAsAsyncEnumerable<TValue>(String, CancellationToken)")]
    [RequiresDynamicCode("Calls System.Net.Http.Json.HttpClientJsonExtensions.GetFromJsonAsAsyncEnumerable<TValue>(String, CancellationToken)")]
    public IAsyncEnumerable<Establishment?> GetEstablishmentsAsync(string countryCode, string classificationSectionCode, int max = 1000, int offset = 0, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(countryCode);
        ArgumentException.ThrowIfNullOrEmpty(classificationSectionCode);
        if (max <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(max), "Max must be greater than 0.");
        }

        if (offset < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(offset), "Offset cannot be negative.");
        }

        return client.GetFromJsonAsAsyncEnumerable<Establishment>($"publication/establishments/{Uri.EscapeDataString(countryCode)}/{Uri.EscapeDataString(classificationSectionCode)}?max={max}&offset={offset}&sort=name.value", cancellationToken);
    }
}
