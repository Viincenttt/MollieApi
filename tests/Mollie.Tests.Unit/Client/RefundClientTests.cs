using System;
using System.Collections.Generic;
using System.Linq;
using Mollie.Api.Client;
using System.Net.Http;
using System.Threading.Tasks;
using Shouldly;
using Mollie.Api.Models;
using Mollie.Api.Models.Order.Request;
using Mollie.Api.Models.Payment;
using Mollie.Api.Models.Refund;
using Mollie.Api.Models.Refund.Request;
using RichardSzalay.MockHttp;
using Xunit;

namespace Mollie.Tests.Unit.Client {
    public class RefundClientTests : BaseClientTests {
        private const string defaultSettlementId = "stl_BkEjN2eBb";
        private readonly string defaultGetRefundResponse = @$"{{
    ""resource"": ""refund"",
    ""id"": ""re_4qqhO89gsT"",
    ""mode"": ""live"",
    ""amount"": {{
        ""currency"": ""EUR"",
        ""value"": ""5.95""
    }},
    ""externalReference"": {{
        ""type"": ""acquirer-reference"",
        ""id"": ""123456789012345""
    }},
    ""settlementId"": ""{defaultSettlementId}"",
    ""status"": ""pending"",
    ""createdAt"": ""2018-03-14T17:09:02.0Z"",
    ""description"": ""Order #33"",
    ""metadata"": {{
         ""bookkeeping_id"": 12345
    }},
    ""paymentId"": ""tr_WDqYK6vllg"",
    ""_embedded"": {{
        ""payment"": {{
            ""resource"": ""payment"",
            ""id"": ""tr_WDqYK6vllg""
        }}
    }},
    ""_links"": {{
        ""self"": {{
            ""href"": ""https://api.mollie.com/v2/payments/tr_WDqYK6vllg/refunds/re_4qqhO89gsT"",
            ""type"": ""application/hal+json""
        }},
        ""payment"": {{
            ""href"": ""https://api.mollie.com/v2/payments/tr_WDqYK6vllg"",
            ""type"": ""application/hal+json""
        }},
        ""documentation"": {{
            ""href"": ""https://docs.mollie.com/reference/v2/refunds-api/get-refund"",
            ""type"": ""text/html""
        }}
    }}
}}";

        [Theory]
        [InlineData("payments/paymentId/refunds/refundId", null, false)]
        [InlineData("payments/paymentId/refunds/refundId", false, false)]
        [InlineData("payments/paymentId/refunds/refundId?testmode=true", true, false)]
        [InlineData("payments/paymentId/refunds/refundId?embed=payment", null, true)]
        public async Task GetRefundAsync_TestModeParameterCase_QueryStringOnlyContainsTestModeParameterIfTrue(string expectedUrl, bool? testModeParameter, bool embedPayment) {
            // Given: We make a request to retrieve a payment without wanting any extra data
            bool testMode = testModeParameter ?? false;
            var mockHttp = CreateMockHttpMessageHandler(HttpMethod.Get, $"{BaseMollieClient.DefaultBaseApiEndPoint}{expectedUrl}", defaultGetRefundResponse);
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("abcde", httpClient);

            // When: We send the request
            var result = await refundClient.GetPaymentRefundAsync("paymentId", "refundId", testmode: testMode, embedPayment: embedPayment);

            // Then
            mockHttp.VerifyNoOutstandingExpectation();
            result.Success.ShouldBeTrue();
            result.Data.ShouldNotBeNull();
            result.Data.Mode.ShouldBe(Mode.Live);
            result.Data.ExternalReference.ShouldNotBeNull();
            result.Data.ExternalReference.Type.ShouldBe(RefundExternalReferenceType.AcquirerReference);
            result.Data.ExternalReference.Id.ShouldBe("123456789012345");
            result.Data.Embedded!.Payment!.Id.ShouldBe("tr_WDqYK6vllg");
        }

        [Fact]
        public async Task GetRefundLists_EmbedPayment_QueryStringContainsEmbedParameter() {
            // Given: We make requests to retrieve refunds with the payment embedded
            const string emptyListResponse = @"{ ""count"": 0, ""_embedded"": { ""refunds"": [] } }";
            var mockHttp = new MockHttpMessageHandler();
            mockHttp.Expect(HttpMethod.Get, $"{BaseMollieClient.DefaultBaseApiEndPoint}payments/paymentId/refunds?embed=payment")
                .Respond("application/json", emptyListResponse);
            mockHttp.Expect(HttpMethod.Get, $"{BaseMollieClient.DefaultBaseApiEndPoint}refunds?embed=payment")
                .Respond("application/json", emptyListResponse);
            using var refundClient = new RefundClient("abcde", mockHttp.ToHttpClient());

            // When: We send the requests
            var paymentRefunds = await refundClient.GetPaymentRefundListAsync("paymentId", embedPayment: true);
            var allRefunds = await refundClient.GetRefundListAsync(embedPayment: true);

            // Then
            mockHttp.VerifyNoOutstandingExpectation();
            paymentRefunds.Success.ShouldBeTrue();
            allRefunds.Success.ShouldBeTrue();
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task CreateRefundAsync_NoPaymentIdIsGiven_ArgumentExceptionIsThrown(string? paymentId) {
            // Given: We create a refund without specifying a paymentId
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);
            var refund = new RefundRequest  {
                Amount = new Amount(Currency.EUR, 100.00m)
            };

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.CreatePaymentRefundAsync(paymentId, refund));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'paymentId' is null or empty");
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task CreateRefundAsync_WithReverseRouting_ResponseIsDeserializedInExpectedFormat(bool reverseRouting) {
            // Given: We create a refund with a routing destination
            const string paymentId = "tr_7UhSN1zuXS";
            var refundRequest = new RefundRequest  {
                Amount = new Amount(Currency.EUR, 100.00m),
                ReverseRouting = reverseRouting
            };
            string expectedStringValue = reverseRouting.ToString().ToLowerInvariant();
            string expectedRoutingInformation = $"\"reverseRouting\": {expectedStringValue}";
            string expectedJsonResponse = @$"{{
  ""resource"": ""refund"",
  ""id"": ""re_4qqhO89gsT"",
  ""description"": """",
  ""amount"": {{
    ""currency"": ""EUR"",
    ""value"": ""100.00""
  }},
  ""reverseRouting"": {expectedStringValue},
  ""status"": ""pending"",
  ""metadata"": null,
  ""paymentId"": ""{paymentId}"",
  ""createdAt"": ""2023-03-14T17:09:02.0Z""
}}";
            var mockHttp = CreateMockHttpMessageHandler(
                HttpMethod.Post,
                $"{BaseMollieClient.DefaultBaseApiEndPoint}payments/{paymentId}/refunds",
                expectedJsonResponse,
                expectedRoutingInformation);
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We create the refund
            var result = await refundClient.CreatePaymentRefundAsync(paymentId, refundRequest);

            // Then
            mockHttp.VerifyNoOutstandingExpectation();
            result.Success.ShouldBeTrue();
            result.Data!.ReverseRouting.ShouldBe(reverseRouting);
            result.Data.RoutingReversals.ShouldBeNull();
        }

        [Fact]
        public async Task CreateRefundAsync_WithRoutingInformation_ResponseIsDeserializedInExpectedFormat() {
            // Given: We create a refund with a routing destination
            const string paymentId = "tr_7UhSN1zuXS";
            var refundRequest = new RefundRequest  {
                Amount = new Amount(Currency.EUR, 100.00m),
                ExternalReference = new RefundExternalReference { Type = RefundExternalReferenceType.AcquirerReference, Id = "123456789012345" },
                ReverseRouting = null,
                RoutingReversals = new List<RoutingReversal> {
                    new() {
                        Amount = new Amount(Currency.EUR, 50.00m),
                        Source = new RoutingDestination {
                            Type = "organization",
                            OrganizationId = "organization-id"
                        }
                    }
                }
            };
            string expectedRoutingInformation = $"\"externalReference\":{{\"type\":\"acquirer-reference\",\"id\":\"123456789012345\"}},\"routingReversals\":[{{\"amount\":{{\"currency\":\"EUR\",\"value\":\"50.00\"}},\"source\":{{\"type\":\"organization\",\"organizationId\":\"organization-id\"}}}}]}}";
            string expectedJsonResponse = @$"{{
  ""resource"": ""refund"",
  ""id"": ""re_4qqhO89gsT"",
  ""description"": """",
  ""amount"": {{
    ""currency"": ""EUR"",
    ""value"": ""100.00""
  }},
  ""routingReversals"": [
    {{
      ""amount"": {{
        ""currency"": ""EUR"",
        ""value"": ""50.00""
      }},
      ""source"": {{
        ""type"": ""organization"",
        ""organizationId"": ""organization-id""
      }}
    }}
  ],
  ""status"": ""pending"",
  ""metadata"": null,
  ""paymentId"": ""{paymentId}"",
  ""createdAt"": ""2023-03-14T17:09:02.0Z""
}}";
            var mockHttp = CreateMockHttpMessageHandler(
                HttpMethod.Post,
                $"{BaseMollieClient.DefaultBaseApiEndPoint}payments/{paymentId}/refunds",
                expectedJsonResponse,
                expectedRoutingInformation);
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We create the refund
            var result = await refundClient.CreatePaymentRefundAsync(paymentId, refundRequest);

            // Then
            mockHttp.VerifyNoOutstandingExpectation();
            result.Success.ShouldBeTrue();
            result.Data!.RoutingReversals.ShouldBeEquivalentTo(refundRequest.RoutingReversals);
            result.Data.ReverseRouting.ShouldBeNull();
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task GetRefundListAsync_NoPaymentIdIsGiven_ArgumentExceptionIsThrown(string? paymentId) {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.GetPaymentRefundListAsync(paymentId));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'paymentId' is null or empty");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task GetRefundAsync_NoPaymentIdIsGiven_ArgumentExceptionIsThrown(string? paymentId) {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.GetPaymentRefundAsync(paymentId, "refund-id"));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'paymentId' is null or empty");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task GetRefundAsync_NoRefundIsGiven_ArgumentExceptionIsThrown(string? refundId) {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.GetPaymentRefundAsync("payment-id", refundId));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'refundId' is null or empty");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task CancelRefundAsync_NoPaymentIdIsGiven_ArgumentExceptionIsThrown(string? paymentId) {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.CancelPaymentRefundAsync(paymentId, "refund-id"));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'paymentId' is null or empty");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task CancelRefundAsync_NoRefundIsGiven_ArgumentExceptionIsThrown(string? refundId) {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.CancelPaymentRefundAsync("payment-id", refundId));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'refundId' is null or empty");
        }

        [Theory]
        [InlineData(null, null, false, "")]
        [InlineData("from", null, false, "?from=from")]
        [InlineData("from", 50, false, "?from=from&limit=50")]
        [InlineData(null, null, true, "?testmode=true")]
        public async Task GetOrderRefundListAsync_QueryParameterOptions_CorrectParametersAreAdded(string? from, int? limit, bool testmode, string expectedQueryString) {
            // Given: We make a request to retrieve the list of orders
            const string orderId = "abcde";
            var mockHttp = CreateMockHttpMessageHandler(HttpMethod.Get, $"{BaseMollieClient.DefaultBaseApiEndPoint}orders/{orderId}/refunds{expectedQueryString}", defaultOrderJsonResponse);
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
            await refundClient.GetOrderRefundListAsync(orderId, from, limit, testmode);

            // Then
            mockHttp.VerifyNoOutstandingRequest();
        }

        [Fact]
        public async Task CreateOrderRefundAsync_WithRequiredParameters_ResponseIsDeserializedInExpectedFormat()
        {
            // Given: We create a refund request with only the required parameters
            const string orderId = "ord_stTC2WHAuS";
            var orderRefundRequest = new OrderRefundRequest
            {
                Description = "description",
                Lines = new[]
                {
                    new OrderLineDetails()
                    {
                        Id = "odl_dgtxyl",
                        Quantity = 1,
                        Amount = new Amount(Currency.EUR, 399.00m)
                    }
                },
                Metadata = "my-metadata"
            };
            string url = $"{BaseMollieClient.DefaultBaseApiEndPoint}orders/{orderId}/refunds";
            var mockHttp = CreateMockHttpMessageHandler(HttpMethod.Post, url, defaultOrderRefundJsonResponse);
            HttpClient httpClient = mockHttp.ToHttpClient();
            RefundClient refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
            var result = await refundClient.CreateOrderRefundAsync(orderId, orderRefundRequest);

            // Then
            mockHttp.VerifyNoOutstandingExpectation();
            result.Success.ShouldBeTrue();
            var response = result.Data!;
            response.Resource.ShouldBe("refund");
            response.Id.ShouldBe("re_4qqhO89gsT");
            response.Description.ShouldBe("description");
            response.Status.ShouldBe("pending");
            response.CreatedAt!.Value.ToUniversalTime().ShouldBe(new DateTimeOffset(2018, 3, 14, 17, 09, 02, TimeSpan.Zero));
            response.PaymentId.ShouldBe("tr_WDqYK6vllg");
            response.OrderId.ShouldBe(orderId);
            response.Lines.Count().ShouldBe(1);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task CreateOrderRefundAsync_NoOrderIdIsGiven_ArgumentExceptionIsThrown(string? orderId) {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);
            var request = new OrderRefundRequest()
            {
                Lines = new List<OrderLineDetails>()
            };

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.CreateOrderRefundAsync(orderId, request));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'orderId' is null or empty");
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public async Task GetOrderRefundListAsync_NoOrderIdIsGiven_ArgumentExceptionIsThrown(string? orderId) {
            // Arrange
            var mockHttp = new MockHttpMessageHandler();
            HttpClient httpClient = mockHttp.ToHttpClient();
            using var refundClient = new RefundClient("api-key", httpClient);

            // When: We send the request
#pragma warning disable CS8604 // Possible null reference argument.
            var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await refundClient.GetOrderRefundListAsync(orderId));
#pragma warning restore CS8604 // Possible null reference argument.

            // Then
            exception.Message.ShouldBe("Required URL argument 'orderId' is null or empty");
        }

        private const string defaultOrderJsonResponse = @"{
            ""resource"": ""order"",
            ""id"": ""ord_kEn1PlbGa"",
            ""profileId"": ""pfl_URR55HPMGx"",
            ""method"": ""ideal"",
            ""amount"": {
                ""value"": ""1027.99"",
                ""currency"": ""EUR""
            },
        }";

        private const string defaultOrderRefundJsonResponse = @"{
    ""resource"": ""refund"",
    ""id"": ""re_4qqhO89gsT"",
    ""amount"": {
        ""currency"": ""EUR"",
        ""value"": ""698.00""
    },
    ""status"": ""pending"",
    ""createdAt"": ""2018-03-14T17:09:02.0Z"",
    ""description"": ""description"",
    ""metadata"": {
         ""bookkeeping_id"": 12345
    },
    ""paymentId"": ""tr_WDqYK6vllg"",
    ""orderId"": ""ord_stTC2WHAuS"",
    ""lines"": [
        {
            ""resource"": ""orderline"",
            ""id"": ""odl_dgtxyl"",
            ""orderId"": ""ord_stTC2WHAuS"",
            ""name"": ""LEGO 42083 Bugatti Chiron"",
            ""sku"": ""5702016116977"",
            ""type"": ""physical"",
            ""status"": ""paid"",
            ""metadata"": null,
            ""quantity"": 1,
            ""unitPrice"": {
                ""value"": ""399.00"",
                ""currency"": ""EUR""
            },
            ""vatRate"": ""21.00"",
            ""vatAmount"": {
                ""value"": ""51.89"",
                ""currency"": ""EUR""
            },
            ""discountAmount"": {
                ""value"": ""100.00"",
                ""currency"": ""EUR""
            },
            ""totalAmount"": {
                ""value"": ""299.00"",
                ""currency"": ""EUR""
            },
            ""createdAt"": ""2018-08-02T09:29:56+00:00"",
            ""_links"": {
                ""productUrl"": {
                    ""href"": ""https://shop.lego.com/nl-NL/Bugatti-Chiron-42083"",
                    ""type"": ""text/html""
                },
                ""imageUrl"": {
                    ""href"": ""https://sh-s7-live-s.legocdn.com/is/image//LEGO/42083_alt1?$main$"",
                    ""type"": ""text/html""
                }
            }
        }
    ],
    ""_links"": {
        ""self"": {
            ""href"": ""https://api.mollie.com/v2/payments/tr_WDqYK6vllg/refunds/re_4qqhO89gsT"",
            ""type"": ""application/hal+json""
        },
        ""payment"": {
            ""href"": ""https://api.mollie.com/v2/payments/tr_WDqYK6vllg"",
            ""type"": ""application/hal+json""
        },
        ""order"": {
            ""href"": ""https://api.mollie.com/v2/orders/ord_stTC2WHAuS"",
            ""type"": ""application/hal+json""
        },
        ""documentation"": {
            ""href"": ""https://docs.mollie.com/reference/v2/refunds-api/create-order-refund"",
            ""type"": ""text/html""
        }
    }
}";
    }
}
