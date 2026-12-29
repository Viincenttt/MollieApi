using Mollie.Api.Models.Payment.Response;

namespace Mollie.Api.Models.Capture.Response;

public record CaptureEmbeddedResponse {
    /// <summary>
    /// The payment this capture belongs to. Only present when the payment is embedded.
    /// </summary>
    public PaymentResponse? Payment { get; set; }
}
