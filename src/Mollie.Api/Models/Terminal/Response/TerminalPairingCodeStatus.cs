namespace Mollie.Api.Models.Terminal.Response;

public static class TerminalPairingCodeStatus {
    /// <summary>
    /// Valid and ready to use.
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// Past its expiry date. Cannot be used to pair new terminals.
    /// </summary>
    public const string Expired = "expired";

    /// <summary>
    /// Manually revoked. Cannot be used to pair new terminals.
    /// </summary>
    public const string Revoked = "revoked";
}
