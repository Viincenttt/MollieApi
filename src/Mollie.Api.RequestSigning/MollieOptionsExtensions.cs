using Mollie.Api.Options;
using Mollie.Api.RequestSigning;

namespace Mollie.Api;

public static class MollieOptionsExtensions {
    /// <summary>
    /// Signs every request to the Mollie API with your Ed25519 private key.
    /// </summary>
    /// <param name="options">The options to configure</param>
    /// <param name="privateKeyPem">The contents of the unencrypted PEM file that contains your Ed25519 private key</param>
    /// <returns>The configured options</returns>
    public static MollieOptions UseRequestSigning(this MollieOptions options, string privateKeyPem) {
        options.RequestSigner = new Ed25519RequestSigner(privateKeyPem);
        return options;
    }
}
