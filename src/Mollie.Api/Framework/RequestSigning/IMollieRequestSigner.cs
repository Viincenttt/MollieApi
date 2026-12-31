using System.Threading;
using System.Threading.Tasks;

namespace Mollie.Api.Framework.RequestSigning;

/// <summary>
/// Signs requests to the Mollie API. Implement this interface to sign with a key that is stored in, for example, a
/// key vault.
/// </summary>
public interface IMollieRequestSigner {
    /// <summary>
    /// Signs the payload of a request with your Ed25519 private key.
    /// </summary>
    /// <param name="payload">The bytes to sign</param>
    /// <param name="cancellationToken">Token to cancel the request</param>
    /// <returns>The raw signature. It is base64-encoded by the library.</returns>
    Task<byte[]> SignAsync(byte[] payload, CancellationToken cancellationToken = default);
}
