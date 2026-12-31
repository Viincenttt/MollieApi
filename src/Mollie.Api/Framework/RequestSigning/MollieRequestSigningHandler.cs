using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mollie.Api.Framework.RequestSigning;

/// <summary>
/// Adds the X-Client-Signature and X-Client-Signed-At headers to every request. When you use AddMollieApi this handler
/// is added for you. Use it directly when you create the API clients manually.
/// </summary>
public sealed class MollieRequestSigningHandler : DelegatingHandler {
    private const string SignatureHeader = "X-Client-Signature";
    private const string SignedAtHeader = "X-Client-Signed-At";
    private const string IdempotencyKeyHeader = "Idempotency-Key";

    private readonly IMollieRequestSigner _requestSigner;

    /// <summary>
    /// Creates a handler without an inner handler, for use with IHttpClientFactory.
    /// </summary>
    /// <param name="requestSigner">The signer that signs the requests</param>
    public MollieRequestSigningHandler(IMollieRequestSigner requestSigner) {
        _requestSigner = requestSigner ?? throw new ArgumentNullException(nameof(requestSigner));
    }

    /// <summary>
    /// Creates a handler that can be passed directly to a HttpClient.
    /// </summary>
    /// <param name="requestSigner">The signer that signs the requests</param>
    /// <param name="innerHandler">The handler that sends the signed requests</param>
    public MollieRequestSigningHandler(IMollieRequestSigner requestSigner, HttpMessageHandler innerHandler)
        : this(requestSigner) {
        InnerHandler = innerHandler;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        string signedAt = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
        byte[] payload = await BuildPayloadAsync(request, signedAt).ConfigureAwait(false);
        byte[] signature = await _requestSigner.SignAsync(payload, cancellationToken).ConfigureAwait(false);

        // A retried request already contains the headers of the previous attempt
        request.Headers.Remove(SignedAtHeader);
        request.Headers.Remove(SignatureHeader);
        request.Headers.Add(SignedAtHeader, signedAt);
        request.Headers.Add(SignatureHeader, Convert.ToBase64String(signature));

        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<byte[]> BuildPayloadAsync(HttpRequestMessage request, string signedAt) {
        Uri requestUri = request.RequestUri!;
        string idempotencyKey = request.Headers.TryGetValues(IdempotencyKeyHeader, out var values)
            ? values.First()
            : string.Empty;
        byte[] body = request.Content == null
            ? []
            : await request.Content.ReadAsByteArrayAsync().ConfigureAwait(false);

        return Encoding.UTF8.GetBytes(string.Join("\n",
            request.Method.Method.ToLowerInvariant(),
            requestUri.AbsolutePath,
            BuildCanonicalQueryString(requestUri.Query),
            signedAt,
            idempotencyKey,
            ComputeHash(body)));
    }

    private static string BuildCanonicalQueryString(string query) {
        var parameters = query.TrimStart('?')
            .Split(['&'], StringSplitOptions.RemoveEmptyEntries)
            .Select(parameter => parameter.Split(['='], 2))
            .Select(parts => (Key: WebUtility.UrlDecode(parts[0]), Value: parts.Length > 1 ? WebUtility.UrlDecode(parts[1]) : string.Empty))
            .OrderBy(parameter => parameter.Key, StringComparer.Ordinal)
            .Select(parameter => $"{Uri.EscapeDataString(parameter.Key)}={Uri.EscapeDataString(parameter.Value)}");

        return string.Join("&", parameters);
    }

    private static string ComputeHash(byte[] body) {
        using var sha256 = SHA256.Create();
        return BitConverter.ToString(sha256.ComputeHash(body)).Replace("-", string.Empty).ToLowerInvariant();
    }
}
