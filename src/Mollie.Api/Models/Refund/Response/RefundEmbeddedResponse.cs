using Mollie.Api.Models.Payment.Response;

namespace Mollie.Api.Models.Refund.Response;

public record RefundEmbeddedResponse {
    /// <summary>
    /// The payment this refund belongs to. Only present when the payment is embedded.
    /// </summary>
    public PaymentResponse? Payment { get; set; }
}
