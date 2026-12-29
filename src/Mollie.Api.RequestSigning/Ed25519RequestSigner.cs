using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Mollie.Api.Framework.RequestSigning;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.OpenSsl;

namespace Mollie.Api.RequestSigning;

/// <summary>
/// Signs requests to the Mollie API with an Ed25519 private key.
/// </summary>
public sealed class Ed25519RequestSigner : IMollieRequestSigner {
    private readonly Ed25519PrivateKeyParameters _privateKey;

    /// <summary>
    /// Creates a signer from a private key in PEM format.
    /// </summary>
    /// <param name="privateKeyPem">The contents of the unencrypted PEM file that contains your Ed25519 private key</param>
    /// <exception cref="ArgumentException">The value is not an unencrypted Ed25519 private key in PEM format</exception>
    public Ed25519RequestSigner(string privateKeyPem) {
        _privateKey = ReadPrivateKey(privateKeyPem);
    }

    /// <inheritdoc />
    public Task<byte[]> SignAsync(byte[] payload, CancellationToken cancellationToken = default) {
        var signer = new Ed25519Signer();
        signer.Init(forSigning: true, _privateKey);
        signer.BlockUpdate(payload, 0, payload.Length);
        return Task.FromResult(signer.GenerateSignature());
    }

    private static Ed25519PrivateKeyParameters ReadPrivateKey(string privateKeyPem) {
        const string errorMessage = "The value is not an unencrypted Ed25519 private key in PEM format";

        object? key;
        try {
            using var pemReader = new PemReader(new StringReader(privateKeyPem ?? string.Empty));
            key = pemReader.ReadObject();
        }
        catch (Exception exception) {
            throw new ArgumentException(errorMessage, nameof(privateKeyPem), exception);
        }

        return key as Ed25519PrivateKeyParameters
            ?? throw new ArgumentException(errorMessage, nameof(privateKeyPem));
    }
}
