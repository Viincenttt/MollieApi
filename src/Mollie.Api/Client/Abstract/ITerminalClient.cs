using System.Threading;
using System.Threading.Tasks;
using Mollie.Api.Models;
using Mollie.Api.Models.List.Response;
using Mollie.Api.Models.Terminal.Request;
using Mollie.Api.Models.Terminal.Response;
using Mollie.Api.Models.Url;

namespace Mollie.Api.Client.Abstract
{    /// <summary>
     /// Calls in this class are documented in https://docs.mollie.com/reference/v2/terminals-api/overview
     /// </summary>
    public interface ITerminalClient : IBaseMollieClient {
        Task<MollieResult<TerminalResponse>> GetTerminalAsync(string terminalId, bool testmode = false, CancellationToken cancellationToken = default);
        Task<MollieResult<TerminalResponse>> GetTerminalAsync(UrlObjectLink<TerminalResponse> url, CancellationToken cancellationToken = default);
        Task<MollieResult<ListResponse<TerminalResponse>>> GetTerminalListAsync(string? from = null, int? limit = null, string? profileId = null, bool testmode = false, CancellationToken cancellationToken = default);
        Task<MollieResult<ListResponse<TerminalResponse>>> GetTerminalListAsync(UrlObjectLink<ListResponse<TerminalResponse>> url, CancellationToken cancellationToken = default);

        /// <summary>
        /// Request a pairing code to onboard a point-of-sale terminal. Pairing codes expire after 90 days and can be used
        /// multiple times. This endpoint does not support test mode.
        /// </summary>
        /// <param name="request">The pairing code request, containing the profile to pair the terminal with</param>
        /// <param name="includeQrCode">Include a QR code object that can be scanned by the terminal</param>
        /// <param name="cancellationToken">Token to cancel the request</param>
        /// <returns>The requested pairing code</returns>
        Task<MollieResult<TerminalPairingCodeResponse>> CreateTerminalPairingCodeAsync(TerminalPairingCodeRequest request, bool includeQrCode = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a single pairing code by its ID. Pairing codes are deleted one month after they are revoked or expire.
        /// This endpoint does not support test mode.
        /// </summary>
        /// <param name="pairingCodeId">The ID of the pairing code, for example termpc_R7gX5Ea9bC4DkFj3G</param>
        /// <param name="includeQrCode">Include a QR code object that can be scanned by the terminal</param>
        /// <param name="cancellationToken">Token to cancel the request</param>
        /// <returns>The pairing code</returns>
        Task<MollieResult<TerminalPairingCodeResponse>> GetTerminalPairingCodeAsync(string pairingCodeId, bool includeQrCode = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a single pairing code by its URL.
        /// </summary>
        /// <param name="url">The URL of the pairing code</param>
        /// <param name="cancellationToken">Token to cancel the request</param>
        /// <returns>The pairing code</returns>
        Task<MollieResult<TerminalPairingCodeResponse>> GetTerminalPairingCodeAsync(UrlObjectLink<TerminalPairingCodeResponse> url, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a list of your active, expired and revoked pairing codes. This endpoint does not support test mode.
        /// </summary>
        /// <param name="from">Start the result set at the pairing code with this ID</param>
        /// <param name="limit">The maximum number of items to return</param>
        /// <param name="profileId">The ID of the profile to retrieve pairing codes for</param>
        /// <param name="sort">The direction of the result set. Defaults to newest to oldest</param>
        /// <param name="cancellationToken">Token to cancel the request</param>
        /// <returns>A list of pairing codes</returns>
        Task<MollieResult<ListResponse<TerminalPairingCodeResponse>>> GetTerminalPairingCodeListAsync(string? from = null, int? limit = null, string? profileId = null, SortDirection? sort = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieve a list of pairing codes by its URL, for example the next page of a previous list.
        /// </summary>
        /// <param name="url">The URL of the list of pairing codes</param>
        /// <param name="cancellationToken">Token to cancel the request</param>
        /// <returns>A list of pairing codes</returns>
        Task<MollieResult<ListResponse<TerminalPairingCodeResponse>>> GetTerminalPairingCodeListAsync(UrlObjectLink<ListResponse<TerminalPairingCodeResponse>> url, CancellationToken cancellationToken = default);

        /// <summary>
        /// Revoke a pairing code, so that it can no longer be used to onboard new terminals. Terminals that have already
        /// been paired with this code are not affected. This endpoint does not support test mode.
        /// </summary>
        /// <param name="pairingCodeId">The ID of the pairing code, for example termpc_R7gX5Ea9bC4DkFj3G</param>
        /// <param name="cancellationToken">Token to cancel the request</param>
        /// <returns>The revoked pairing code</returns>
        Task<MollieResult<TerminalPairingCodeResponse>> RevokeTerminalPairingCodeAsync(string pairingCodeId, CancellationToken cancellationToken = default);
     }
}
