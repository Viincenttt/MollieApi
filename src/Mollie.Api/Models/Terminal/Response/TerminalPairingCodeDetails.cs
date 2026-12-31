using Mollie.Api.Models.Payment.Response;

namespace Mollie.Api.Models.Terminal.Response;

public record TerminalPairingCodeDetails {
    /// <summary>
    /// The QR code representation of the pairing code.
    /// </summary>
    public QrCode? QrCode { get; set; }
}
