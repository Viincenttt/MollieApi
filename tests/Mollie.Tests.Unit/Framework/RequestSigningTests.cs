using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Mollie.Api;
using Mollie.Api.Client;
using Mollie.Api.Client.Abstract;
using Mollie.Api.Framework;
using Mollie.Api.Framework.RequestSigning;
using Mollie.Api.Models;
using Mollie.Api.Models.Payment.Request;
using Mollie.Api.Options;
using Mollie.Api.RequestSigning;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using Shouldly;
using Xunit;

namespace Mollie.Tests.Unit.Framework;

public class RequestSigningTests {
    private const string EmptyBodyHash = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

    private readonly Ed25519PrivateKeyParameters _privateKey = new(new SecureRandom());
    private readonly RecordingHandler _recordingHandler = new();

    [Fact]
    public async Task PostRequest_BodyAndIdempotencyKeyAreSigned() {
        // Given
        using var paymentClient = CreatePaymentClient();
        var paymentRequest = new PaymentRequest {
            Amount = new Amount(Currency.EUR, 10m),
            Description = "Café",
            RedirectUrl = "https://example.org"
        };

        // When
        using (paymentClient.WithIdempotencyKey("my-key")) {
            _ = await paymentClient.CreatePaymentAsync(paymentRequest);
        }

        // Then
        RecordedRequest request = _recordingHandler.Requests.Single();
        request.IdempotencyKey.ShouldBe("my-key");
        string bodyHash = Convert.ToHexString(SHA256.HashData(request.Body)).ToLowerInvariant();
        VerifySignature(request, $"post\n/v2/payments\n\n{request.SignedAt}\nmy-key\n{bodyHash}");
    }

    [Fact]
    public async Task GetRequest_QueryStringIsSortedAndEncoded() {
        // Given
        using var client = new HttpClient(CreateSigningHandler());

        // When
        await client.GetAsync("https://api.mollie.com/v2/methods?locale=nl_NL&amount%5Bvalue%5D=10.00&include=a+b%2Cc");

        // Then
        RecordedRequest request = _recordingHandler.Requests.Single();
        request.SignedAt!.ShouldMatch(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{3}Z$");
        VerifySignature(request,
            $"get\n/v2/methods\namount%5Bvalue%5D=10.00&include=a%20b%2Cc&locale=nl_NL\n{request.SignedAt}\n\n{EmptyBodyHash}");
    }

    [Fact]
    public async Task AddMollieApi_RequestIsRetried_EveryAttemptIsSignedAgain() {
        // Given
        _recordingHandler.StatusCodes.Enqueue(HttpStatusCode.BadGateway);
        var paymentClient = CreateServiceProvider().GetRequiredService<IPaymentClient>();

        // When
        _ = await paymentClient.GetPaymentAsync("tr_1");

        // Then
        _recordingHandler.Requests.Count.ShouldBe(2);
        _recordingHandler.Requests[0].SignedAt.ShouldNotBe(_recordingHandler.Requests[1].SignedAt);
        foreach (RecordedRequest request in _recordingHandler.Requests) {
            VerifySignature(request,
                $"get\n/v2/payments/tr_1\n\n{request.SignedAt}\n{request.IdempotencyKey}\n{EmptyBodyHash}");
        }
    }

    [Fact]
    public async Task AddMollieApi_ConnectClient_RequestIsNotSigned() {
        // Given
        var connectClient = CreateServiceProvider().GetRequiredService<IConnectClient>();

        // When
        _ = await connectClient.RevokeTokenAsync(new() { TokenTypeHint = "access_token", Token = "token" });

        // Then
        _recordingHandler.Requests.Single().Signature.ShouldBeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a key")]
    [InlineData("-----BEGIN PRIVATE KEY-----\nAAAA\n-----END PRIVATE KEY-----")]
    public void UseRequestSigning_InvalidPrivateKey_ArgumentExceptionIsThrown(string? privateKeyPem) {
        var exception = Assert.Throws<ArgumentException>(() => new MollieOptions().UseRequestSigning(privateKeyPem!));

        exception.ParamName.ShouldBe("privateKeyPem");
    }

    private PaymentClient CreatePaymentClient() => new("test_api-key", new HttpClient(CreateSigningHandler()));

    private MollieRequestSigningHandler CreateSigningHandler() =>
        new(new Ed25519RequestSigner(GetPrivateKeyPem()), _recordingHandler);

    private ServiceProvider CreateServiceProvider() {
        var services = new ServiceCollection();
        services.AddMollieApi(options => {
            options.ApiKey = "test_api-key";
            options.ClientId = "client-id";
            options.ClientSecret = "client-secret";
            options.RetryPolicy = MollieHttpRetryPolicies.TransientHttpErrorRetryPolicy();
            options.UseRequestSigning(GetPrivateKeyPem());
        });
        services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => _recordingHandler));
        return services.BuildServiceProvider();
    }

    private string GetPrivateKeyPem() {
        var writer = new StringWriter();
        using (var pemWriter = new PemWriter(writer)) {
            pemWriter.WriteObject(new Pkcs8Generator(_privateKey));
        }
        return writer.ToString();
    }

    private void VerifySignature(RecordedRequest request, string expectedPayload) {
        byte[] payload = Encoding.UTF8.GetBytes(expectedPayload);
        var verifier = new Ed25519Signer();
        verifier.Init(forSigning: false, _privateKey.GeneratePublicKey());
        verifier.BlockUpdate(payload, 0, payload.Length);
        verifier.VerifySignature(Convert.FromBase64String(request.Signature!)).ShouldBeTrue();
    }

    private record RecordedRequest(string? Signature, string? SignedAt, string? IdempotencyKey, byte[] Body);

    private class RecordingHandler : HttpMessageHandler {
        public List<RecordedRequest> Requests { get; } = [];
        public Queue<HttpStatusCode> StatusCodes { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            byte[] body = request.Content == null ? [] : await request.Content.ReadAsByteArrayAsync(cancellationToken);
            Requests.Add(new RecordedRequest(
                GetHeader(request, "X-Client-Signature"),
                GetHeader(request, "X-Client-Signed-At"),
                GetHeader(request, "Idempotency-Key"),
                body));

            return new HttpResponseMessage(StatusCodes.TryDequeue(out var statusCode) ? statusCode : HttpStatusCode.OK) {
                Content = new StringContent("{}")
            };
        }

        private static string? GetHeader(HttpRequestMessage request, string name) =>
            request.Headers.TryGetValues(name, out var values) ? values.Single() : null;
    }
}
