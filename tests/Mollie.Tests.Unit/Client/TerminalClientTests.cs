using System;
using System.Net.Http;
using System.Threading.Tasks;
using Shouldly;
using Mollie.Api.Client;
using Mollie.Api.Models;
using Mollie.Api.Models.List.Response;
using Mollie.Api.Models.Terminal.Request;
using Mollie.Api.Models.Terminal.Response;
using RichardSzalay.MockHttp;
using Xunit;
using SortDirection = Mollie.Api.Models.SortDirection;

namespace Mollie.Tests.Unit.Client;

public class TerminalClientTests : BaseClientTests {
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task GetTerminalAsync_NoTerminalIdIsGiven_ArgumentExceptionIsThrown(string? terminalId) {
        // Given
        var mockHttp = new MockHttpMessageHandler();
        HttpClient httpClient = mockHttp.ToHttpClient();
        var terminalClient = new TerminalClient("api-key", httpClient);

        // When
#pragma warning disable CS8604 // Possible null reference argument.
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await terminalClient.GetTerminalAsync(terminalId));
#pragma warning restore CS8604 // Possible null reference argument.

        // Then
        exception.Message.ShouldBe("Required URL argument 'terminalId' is null or empty");
    }

    [Fact]
    public async Task GetTerminalAsync_WithTerminalId_ResponseIsDeserializedInExpectedFormat() {
        // Given
        const string terminalId = "terminal-id";
        const string description = "terminal-description";
        const string serialNumber = "serial-number";
        const string brand = "brand";
        const string model = "model";
        string jsonToReturnInMockResponse = CreateTerminalJsonResponse(terminalId, description, serialNumber, brand, model);
        var mockHttp = new MockHttpMessageHandler();
        mockHttp.When($"{BaseMollieClient.DefaultBaseApiEndPoint}terminals/{terminalId}")
            .With(request => request.Headers.Contains("Idempotency-Key"))
            .Respond("application/json", jsonToReturnInMockResponse);
        HttpClient httpClient = mockHttp.ToHttpClient();
        var terminalClient = new TerminalClient("abcde", httpClient);

        // When
        var result = await terminalClient.GetTerminalAsync(terminalId);
        TerminalResponse response = result.Data!;

        // Then
        mockHttp.VerifyNoOutstandingExpectation();
        result.Success.ShouldBeTrue();
        response.Id.ShouldBe(terminalId);
        response.Description.ShouldBe(description);
        response.SerialNumber.ShouldBe(serialNumber);
        response.Brand.ShouldBe(brand);
        response.Model.ShouldBe(model);
        response.Links.ShouldNotBeNull();
        response.Links.Self.ShouldNotBeNull();
        response.Links.Self.Href.ShouldBe($"https://api.mollie.com/v2/terminals/{terminalId}");
        response.Links.Documentation.ShouldNotBeNull();
    }

    [Theory]
    [InlineData(true, "?testmode=true")]
    [InlineData(false, "")]
    public async Task GetTerminalAsync_QueryParameterOptions_CorrectParametersAreAdded(bool testMode, string expectedQueryString) {
        // Given
        const string terminalId = "terminal-id";
        const string description = "terminal-description";
        const string serialNumber = "serial-number";
        const string brand = "brand";
        const string model = "model";
        string jsonToReturnInMockResponse = CreateTerminalJsonResponse(terminalId, description, serialNumber, brand, model);
        var mockHttp = new MockHttpMessageHandler();
        mockHttp.When($"{BaseMollieClient.DefaultBaseApiEndPoint}terminals/{terminalId}{expectedQueryString}")
            .With(request => request.Headers.Contains("Idempotency-Key"))
            .Respond("application/json", jsonToReturnInMockResponse);
        HttpClient httpClient = mockHttp.ToHttpClient();
        var terminalClient = new TerminalClient("abcde", httpClient);

        // When
        await terminalClient.GetTerminalAsync(terminalId, testMode);

        // Then
        mockHttp.VerifyNoOutstandingRequest();
    }

    [Theory]
    [InlineData(null, null, null, false, "")]
    [InlineData("from", null, null, false, "?from=from")]
    [InlineData("from", 50, null, false, "?from=from&limit=50")]
    [InlineData(null, null, "profile-id", false, "?profileId=profile-id")]
    [InlineData(null, null, "profile-id", true, "?profileId=profile-id&testmode=true")]
    public async Task GetTerminalListAsync_QueryParameterOptions_CorrectParametersAreAdded(string? from, int? limit, string? profileId, bool testmode, string expectedQueryString) {
        // Given
        string jsonToReturnInMockResponse = CreateTerminalListJsonResponse();
        var mockHttp = CreateMockHttpMessageHandler(
            HttpMethod.Get,
            $"{BaseMollieClient.DefaultBaseApiEndPoint}terminals{expectedQueryString}",
            jsonToReturnInMockResponse);
        HttpClient httpClient = mockHttp.ToHttpClient();
        var terminalClient = new TerminalClient("abcde", httpClient);

        // When
        await terminalClient.GetTerminalListAsync(from, limit, profileId, testmode);

        // Then
        mockHttp.VerifyNoOutstandingRequest();
    }

    [Fact]
    public async Task GetTerminalListAsync_ResponseIsDeserializedInExpectedFormat() {
        // Given
        string jsonToReturnInMockResponse = CreateTerminalListJsonResponse();
        var mockHttp = CreateMockHttpMessageHandler(
            HttpMethod.Get,
            $"{BaseMollieClient.DefaultBaseApiEndPoint}terminals",
            jsonToReturnInMockResponse);
        HttpClient httpClient = mockHttp.ToHttpClient();
        var terminalClient = new TerminalClient("abcde", httpClient);

        // When
        var result = await terminalClient.GetTerminalListAsync();
        ListResponse<TerminalResponse> response = result.Data!;

        // Then
        result.Success.ShouldBeTrue();
        response.Count.ShouldBe(1);
        response.Items.Count.ShouldBe(response.Count);
        response.Links.ShouldNotBeNull();
        response.Links.Self.Href.ShouldNotBeNull();
    }

    private string CreateTerminalListJsonResponse() {
        string terminalJson = CreateTerminalJsonResponse("terminal-id", "description", "serial", "brand", "model");

        return @$"{{
    ""count"": 1,
    ""_embedded"": {{
        ""terminals"": [
            {terminalJson}
        ]
    }},
    ""_links"": {{
        ""self"": {{
            ""href"": ""https://api.mollie.com/v2/terminalss?limit=5"",
            ""type"": ""application/hal+json""
        }},
        ""previous"": null,
        ""next"": {{
            ""href"": ""https://api.mollie.com/v2/terminals?from=term_7MgL4wea46qkRcoTZjWEH&limit=5"",
            ""type"": ""application/hal+json""
        }},
        ""documentation"": {{
            ""href"": ""https://docs.mollie.com/reference/v2/terminals-api/list-terminals"",
            ""type"": ""text/html""
        }}
    }}
}}";
    }

    [Theory]
    [InlineData(false, "")]
    [InlineData(true, "?include=details.qrCode")]
    public async Task CreateTerminalPairingCodeAsync_ResponseIsDeserializedInExpectedFormat(bool includeQrCode, string expectedQueryString) {
        // Given
        var mockHttp = CreateMockHttpMessageHandler(
            HttpMethod.Post,
            $"{BaseMollieClient.DefaultBaseApiEndPoint}terminals/pairing-codes{expectedQueryString}",
            PairingCodeJsonResponse,
            @"{""profileId"":""pfl_jA9bC4DkFj3G""}");
        var terminalClient = new TerminalClient("abcde", mockHttp.ToHttpClient());

        // When
        var result = await terminalClient.CreateTerminalPairingCodeAsync(
            new TerminalPairingCodeRequest { ProfileId = "pfl_jA9bC4DkFj3G" }, includeQrCode);

        // Then
        result.Success.ShouldBeTrue();
        result.Data.Resource.ShouldBe("terminal-pairing-code");
        result.Data.Id.ShouldBe(PairingCodeId);
        result.Data.Mode.ShouldBe(Mode.Live);
        result.Data.Code.ShouldBe("20eb5ca1f78b48ae9e2b");
        result.Data.ProfileId.ShouldBe("pfl_jA9bC4DkFj3G");
        result.Data.Status.ShouldBe(TerminalPairingCodeStatus.Active);
        result.Data.Details!.QrCode!.Height.ShouldBe(256);
        result.Data.Details.QrCode.Width.ShouldBe(256);
        result.Data.Details.QrCode.Src.ShouldBe("data:image/svg+xml;base64,PD94");
        result.Data.ExpiresAt.ShouldBe(new DateTimeOffset(2026, 3, 10, 10, 0, 0, TimeSpan.Zero));
        result.Data.RevokedAt.ShouldBeNull();
        result.Data.CreatedAt.ShouldBe(new DateTimeOffset(2025, 12, 10, 10, 0, 0, TimeSpan.Zero));
        result.Data.Links.Profile.Href.ShouldBe("https://api.mollie.com/v2/profiles/pfl_jA9bC4DkFj3G");
        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Theory]
    [InlineData(false, "")]
    [InlineData(true, "?include=details.qrCode")]
    public async Task GetTerminalPairingCodeAsync_QueryParameterOptions_CorrectParametersAreAdded(bool includeQrCode, string expectedQueryString) {
        // Given
        var mockHttp = CreateMockHttpMessageHandler(
            HttpMethod.Get,
            $"{BaseMollieClient.DefaultBaseApiEndPoint}terminals/pairing-codes/{PairingCodeId}{expectedQueryString}",
            PairingCodeJsonResponse);
        var terminalClient = new TerminalClient("abcde", mockHttp.ToHttpClient());

        // When
        var result = await terminalClient.GetTerminalPairingCodeAsync(PairingCodeId, includeQrCode);

        // Then
        result.Success.ShouldBeTrue();
        result.Data.Id.ShouldBe(PairingCodeId);
        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Theory]
    [InlineData(null, null, null, null, "")]
    [InlineData("from", 50, null, null, "?from=from&limit=50")]
    [InlineData(null, null, "profile-id", SortDirection.Asc, "?profileId=profile-id&sort=asc")]
    public async Task GetTerminalPairingCodeListAsync_QueryParameterOptions_CorrectParametersAreAdded(
        string? from, int? limit, string? profileId, SortDirection? sort, string expectedQueryString) {
        // Given
        var mockHttp = CreateMockHttpMessageHandler(
            HttpMethod.Get,
            $"{BaseMollieClient.DefaultBaseApiEndPoint}terminals/pairing-codes{expectedQueryString}",
            PairingCodeListJsonResponse);
        var terminalClient = new TerminalClient("abcde", mockHttp.ToHttpClient());

        // When
        var result = await terminalClient.GetTerminalPairingCodeListAsync(from, limit, profileId, sort);

        // Then
        result.Success.ShouldBeTrue();
        result.Data.Items.ShouldHaveSingleItem().Id.ShouldBe(PairingCodeId);
        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Fact]
    public async Task RevokeTerminalPairingCodeAsync_ResponseIsDeserializedInExpectedFormat() {
        // Given
        string jsonResponse = PairingCodeJsonResponse
            .Replace(@"""active""", @"""revoked""")
            .Replace(@"""revokedAt"": null", @"""revokedAt"": ""2025-12-10T10:03:23+00:00""");
        var mockHttp = CreateMockHttpMessageHandler(
            HttpMethod.Delete,
            $"{BaseMollieClient.DefaultBaseApiEndPoint}terminals/pairing-codes/{PairingCodeId}",
            jsonResponse);
        var terminalClient = new TerminalClient("abcde", mockHttp.ToHttpClient());

        // When
        var result = await terminalClient.RevokeTerminalPairingCodeAsync(PairingCodeId);

        // Then
        result.Success.ShouldBeTrue();
        result.Data.Status.ShouldBe(TerminalPairingCodeStatus.Revoked);
        result.Data.RevokedAt.ShouldBe(new DateTimeOffset(2025, 12, 10, 10, 3, 23, TimeSpan.Zero));
        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task PairingCodeMethods_NoPairingCodeIdIsGiven_ArgumentExceptionIsThrown(string? pairingCodeId) {
        // Given
        var terminalClient = new TerminalClient("abcde", new MockHttpMessageHandler().ToHttpClient());

        // When
        var getException = await Assert.ThrowsAsync<ArgumentException>(() => terminalClient.GetTerminalPairingCodeAsync(pairingCodeId!));
        var revokeException = await Assert.ThrowsAsync<ArgumentException>(() => terminalClient.RevokeTerminalPairingCodeAsync(pairingCodeId!));

        // Then
        getException.Message.ShouldBe("Required URL argument 'pairingCodeId' is null or empty");
        revokeException.Message.ShouldBe("Required URL argument 'pairingCodeId' is null or empty");
    }

    private const string PairingCodeId = "termpc_R7gX5Ea9bC4DkFj3G";

    private const string PairingCodeJsonResponse = @"{
    ""resource"": ""terminal-pairing-code"",
    ""id"": ""termpc_R7gX5Ea9bC4DkFj3G"",
    ""mode"": ""live"",
    ""code"": ""20eb5ca1f78b48ae9e2b"",
    ""profileId"": ""pfl_jA9bC4DkFj3G"",
    ""status"": ""active"",
    ""details"": {
        ""qrCode"": {
            ""height"": 256,
            ""width"": 256,
            ""src"": ""data:image/svg+xml;base64,PD94""
        }
    },
    ""expiresAt"": ""2026-03-10T10:00:00+00:00"",
    ""revokedAt"": null,
    ""createdAt"": ""2025-12-10T10:00:00+00:00"",
    ""_links"": {
        ""self"": {
            ""href"": ""https://api.mollie.com/v2/terminals/pairing-codes/termpc_R7gX5Ea9bC4DkFj3G"",
            ""type"": ""application/hal+json""
        },
        ""profile"": {
            ""href"": ""https://api.mollie.com/v2/profiles/pfl_jA9bC4DkFj3G"",
            ""type"": ""application/hal+json""
        },
        ""documentation"": {
            ""href"": ""https://docs.mollie.com/reference/terminals-get-pairing-code"",
            ""type"": ""text/html""
        }
    }
}";

    private const string PairingCodeListJsonResponse = @"{
    ""count"": 1,
    ""_embedded"": {
        ""terminal-pairing-codes"": [" + PairingCodeJsonResponse + @"]
    },
    ""_links"": {
        ""self"": {
            ""href"": ""https://api.mollie.com/v2/terminals/pairing-codes"",
            ""type"": ""application/hal+json""
        },
        ""previous"": null,
        ""next"": null,
        ""documentation"": {
            ""href"": ""https://docs.mollie.com/reference/terminals-list-pairing-codes"",
            ""type"": ""text/html""
        }
    }
}";

    private string CreateTerminalJsonResponse(string terminalId, string description, string serialNumber, string brand, string model) {
        return $@"{{
    ""id"": ""{terminalId}"",
    ""profileId"": ""pfl_QkEhN94Ba"",
    ""status"": ""active"",
    ""brand"": ""{brand}"",
    ""model"": ""{model}"",
    ""serialNumber"": ""{serialNumber}"",
    ""currency"": ""EUR"",
    ""description"": ""{description}"",
    ""createdAt"": ""2022-02-12T11:58:35.0Z"",
    ""updatedAt"": ""2022-11-15T13:32:11+00:00"",
    ""deactivatedAt"": ""2022-02-12T12:13:35.0Z"",
    ""_links"": {{
        ""self"": {{
            ""href"": ""https://api.mollie.com/v2/terminals/{terminalId}"",
            ""type"": ""application/hal+json""
        }},
        ""documentation"": {{
            ""href"": ""https://docs.mollie.com/reference/v2/terminals-api/get-terminal"",
            ""type"": ""text/html""
        }}
    }}
}}";
    }
}
