using Aster.Net.Enums;
using Aster.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using System.Threading;
using System.Threading.Tasks;

namespace Aster.Net.Interfaces.Clients.SpotV3Api
{
    /// <summary>
    /// Aster Spot account endpoints. Account endpoints include balance info, withdraw/deposit info and requesting and account settings
    /// </summary>
    public interface IAsterRestClientSpotV3ApiAccount
    {
        /// <summary>
        /// Get user fee rates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/spot-v3/market-data/#get-symbol-fees" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/commissionRate
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="receiveWindow">["<c>recvWindow</c>"] The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<AsterUserCommission>> GetUserCommissionRateAsync(string symbol, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Transfer between Spot and Futures account
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/spot-v3/account%26trades/#perp-spot-transfer-trade" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/asset/wallet/transfer
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>asset</c>"] Asset to transfer</param>
        /// <param name="direction">["<c>kindType</c>"] Transfer direction</param>
        /// <param name="quantity">["<c>amount</c>"] Quantity</param>
        /// <param name="clientOrderId">["<c>clientTranId</c>"] Client defined id</param>
        /// <param name="receiveWindow">["<c>recvWindow</c>"] The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<AsterTransferResult>> TransferAsync(string asset, TransferDirection direction, decimal quantity, string? clientOrderId = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Get account info and balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/spot-v3/account%26trades/#account-information-user_data" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/account
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">["<c>recvWindow</c>"] The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<AsterSpotAccountInfo>> GetAccountInfoAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Start a user stream. The resulting listen key can be used to subscribe to the user stream using the socket client. The stream will close after 60 minutes unless <see cref="KeepAliveUserStreamAsync">KeepAliveUserStreamAsync</see> is called.
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/spot-v3/websocket-account-info/#generate-listen-key-user_stream" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/listenKey
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<string>> StartUserStreamAsync(CancellationToken ct = default);

        /// <summary>
        /// Keep alive the user stream. This should be called every 30 minutes to prevent the user stream being stopped
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/spot-v3/websocket-account-info/#extend-listen-key-validity-period-user_stream" /><br />
        /// Endpoint:<br />
        /// PUT /api/v3/listenKey
        /// </para>
        /// </summary>
        /// <param name="listenKey">["<c>listenKey</c>"] The listen key to keep alive</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> KeepAliveUserStreamAsync(string listenKey, CancellationToken ct = default);

        /// <summary>
        /// Stop the user stream, no updates will be send anymore
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/spot-v3/websocket-account-info/#close-listen-key-user_stream" /><br />
        /// Endpoint:<br />
        /// DELETE /api/v3/listenKey
        /// </para>
        /// </summary>
        /// <param name="listenKey">["<c>listenKey</c>"] The listen key to stop</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult> StopUserStreamAsync(string listenKey, CancellationToken ct = default);

        /// <summary>
        /// Approve a builder to charge a fee, uses the parameters from the client options
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/asterCode/spot-endpoints/#approve-spot-builder-spot_trade" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/approveBuilder
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> ApproveBuilderAsync(CancellationToken ct = default);

        /// <summary>
        /// Approve a builder to charge a fee
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/asterCode/spot-endpoints/#approve-spot-builder-spot_trade" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/approveBuilder
        /// </para>
        /// </summary>
        /// <param name="builderAddress">["<c>builder</c>"] The builder address</param>
        /// <param name="maxFeeRate">["<c>maxFeeRate</c>"] Max fee rate in percentage the builder can charge. 0.001 = 0.1%</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> ApproveBuilderAsync(string builderAddress, decimal maxFeeRate, CancellationToken ct = default);

        /// <summary>
        /// Update a previously approved builder
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/asterCode/spot-endpoints/#update-spot-builder-spot_trade" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/updateBuilder
        /// </para>
        /// </summary>
        /// <param name="builderAddress">["<c>builder</c>"] The builder address</param>
        /// <param name="newMaxFeeRate">["<c>maxFeeRate</c>"] Max new fee rate the builder can charge. 0.001 = 0.1%</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> UpdateBuilderAsync(string builderAddress, decimal newMaxFeeRate, CancellationToken ct = default);

        /// <summary>
        /// Remove a previously approved builder
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/asterCode/spot-endpoints/#delete-spot-builder-spot_trade" /><br />
        /// Endpoint:<br />
        /// DELETE /api/v3/delBuilder
        /// </para>
        /// </summary>
        /// <param name="builderAddress">["<c>builder</c>"] The builder address</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> DeleteBuilderAsync(string builderAddress, CancellationToken ct = default);

        /// <summary>
        /// Get approved builders
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/asterCode/spot-endpoints/#get-spot-builders-user_data" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/builder
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<AsterBuilder[]>> GetApprovedBuildersAsync(CancellationToken ct = default);
    }
}
