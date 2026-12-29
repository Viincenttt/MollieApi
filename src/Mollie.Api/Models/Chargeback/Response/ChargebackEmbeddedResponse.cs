using Mollie.Api.Models.Payment.Response;

namespace Mollie.Api.Models.Chargeback.Response;

public record ChargebackEmbeddedResponse {
    /// <summary>
    /// The payment this chargeback belongs to. Only present when the payment is embedded.
    /// </summary>
    public PaymentResponse? Payment { get; set; }
}
