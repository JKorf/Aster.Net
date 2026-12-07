using CryptoExchange.Net.Objects;
using System;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Objects.Sockets;
using Aster.Net.Objects.Models;
using System.Collections.Generic;
using Aster.Net.Enums;
using CryptoExchange.Net.Interfaces.Clients;

namespace Aster.Net.Interfaces.Clients.FuturesV3Api
{
    /// <summary>
    /// Aster Futures streams
    /// </summary>
    public interface IAsterSocketClientFuturesV3Api : ISocketApiClient<AsterCredentials>, IDisposable
    {
        /// <summary>
        /// Subscribe to aggregated trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#aggregate-trade-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@aggTrade
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToAggregatedTradeUpdatesAsync(string symbol, Action<DataEvent<AsterAggregatedTradeUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to aggregated trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#aggregate-trade-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@aggTrade
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToAggregatedTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<AsterAggregatedTradeUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to the aggregated trades update stream in high-performance mode<br />
        /// More info about high-performance mode can be found here: <a href="https://cryptoexchange.jkorf.dev/client-libs/features/performance" />
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#aggregate-trade-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@aggTrade
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected</returns>
        Task<WebSocketResult<HighPerfUpdateSubscription>> SubscribeToAggregatedTradeUpdatesPerfAsync(IEnumerable<string> symbols, Action<AsterAggregatedTradeUpdate> onMessage, CancellationToken ct);

        /// <summary>
        /// Subscribe to mark price updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#mark-price-stream" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@markPrice[@1s]
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="updateInterval">The interval for updates in milliseconds, either 1000 or 3000</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(string symbol, int? updateInterval, Action<DataEvent<AsterMarkPriceUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mark price updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#mark-price-stream" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@markPrice[@1s]
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols</param>
        /// <param name="updateInterval">The interval for updates in milliseconds, either 1000 or 3000</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(IEnumerable<string> symbols, int? updateInterval, Action<DataEvent<AsterMarkPriceUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mark price updates for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#mark-price-stream-for-all-market" /><br />
        /// Endpoint:<br />
        /// !markPrice@arr[@1s]
        /// </para>
        /// </summary>
        /// <param name="updateInterval">The interval for updates in milliseconds, either 1000 or 3000</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(int? updateInterval, Action<DataEvent<AsterMarkPriceUpdate[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#klinecandlestick-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@kline_&lt;interval&gt;
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="interval">Interval for the klines</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<AsterKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#klinecandlestick-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@kline_&lt;interval&gt;
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="interval">Interval for the klines</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<AsterKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#klinecandlestick-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@kline_&lt;interval&gt;
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="intervals">Intervals for the klines</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, IEnumerable<KlineInterval> intervals, Action<DataEvent<AsterKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#klinecandlestick-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@kline_&lt;interval&gt;
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="intervals">Intervals for the klines</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, IEnumerable<KlineInterval> intervals, Action<DataEvent<AsterKlineUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini price ticker updates for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#all-market-mini-tickers-stream" /><br />
        /// Endpoint:<br />
        /// !miniTicker@arr
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMiniTickerUpdatesAsync(Action<DataEvent<AsterMiniTickUpdate[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini price ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-mini-ticker-stream" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@miniTicker
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMiniTickerUpdatesAsync(string symbol, Action<DataEvent<AsterMiniTickUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mini price ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-mini-ticker-stream" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@miniTicker
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMiniTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<AsterMiniTickUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribes to mini ticker updates stream in high-performance mode<br />
        /// More info about high-performance mode can be found here: <a href="https://cryptoexchange.jkorf.dev/client-libs/features/performance" />
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-mini-ticker-stream" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@miniTicker
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected</returns>
        Task<WebSocketResult<HighPerfUpdateSubscription>> SubscribeToMiniTickerUpdatesPerfAsync(IEnumerable<string> symbols, Action<AsterMiniTickUpdate> onMessage, CancellationToken ct);

        /// <summary>
        /// Subscribe to price ticker updates for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#all-market-tickers-streams" /><br />
        /// Endpoint:<br />
        /// !ticker@arr
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<AsterTickerUpdate[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to price ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-ticker-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@ticker
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<AsterTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to price ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-ticker-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@ticker
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<AsterTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to book ticker updates for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#all-book-tickers-stream" /><br />
        /// Endpoint:<br />
        /// !bookTicker
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(Action<DataEvent<AsterBookTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to book ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-book-ticker-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(string symbol, Action<DataEvent<AsterBookTickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to book ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-book-ticker-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBookTickerUpdatesAsync(IEnumerable<string> symbol, Action<DataEvent<AsterBookTickerUpdate>> onMessage, CancellationToken ct = default);
        /// <summary>
        /// Subscribe to the book ticker update stream in high-performance mode<br />
        /// More info about high-performance mode can be found here: <a href="https://cryptoexchange.jkorf.dev/client-libs/features/performance" />
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#individual-symbol-book-ticker-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected</returns>
        Task<WebSocketResult<HighPerfUpdateSubscription>> SubscribeToBookTickerUpdatesPerfAsync(IEnumerable<string> symbols, Action<AsterBookTickerUpdate> onMessage, CancellationToken ct);

        /// <summary>
        /// Subscribe to liquidation updates for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#all-market-liquidation-order-streams" /><br />
        /// Endpoint:<br />
        /// !forceOrder@arr
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToLiquidationUpdatesAsync(Action<DataEvent<AsterLiquidationUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to liquidation updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#liquidation-order-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@forceOrder
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToLiquidationUpdatesAsync(string symbol, Action<DataEvent<AsterLiquidationUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to liquidation updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#liquidation-order-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@forceOrder
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToLiquidationUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<AsterLiquidationUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to snapshot order book updates for the top x rows
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#partial-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@depth&lt;levels&gt;[@&lt;updateInterval&gt;ms]
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="levels">Number of rows, 5, 10 or 20</param>
        /// <param name="updateInterval">Update interval in milliseconds, either 100, 250 or 500</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPartialOrderBookUpdatesAsync(string symbol, int levels, int? updateInterval, Action<DataEvent<AsterOrderBookUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to snapshot order book updates for the top x rows
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#partial-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@depth&lt;levels&gt;[@&lt;updateInterval&gt;ms]
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols</param>
        /// <param name="levels">Number of rows, 5, 10 or 20</param>
        /// <param name="updateInterval">Update interval in milliseconds, either 100, 250 or 500</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPartialOrderBookUpdatesAsync(IEnumerable<string> symbols, int levels, int? updateInterval, Action<DataEvent<AsterOrderBookUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the depth updates stream in high-performance mode<br />
        /// More info about high-performance mode can be found here: <a href="https://cryptoexchange.jkorf.dev/client-libs/features/performance" />
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#partial-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@depth&lt;levels&gt;[@&lt;updateInterval&gt;ms]
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe</param>
        /// <param name="levels">Number of rows, 5, 10 or 20</param>
        /// <param name="updateInterval">Update interval in milliseconds, either 100, 250 or 500</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected</returns>
        Task<WebSocketResult<HighPerfUpdateSubscription>> SubscribeToPartialOrderBookUpdatesPerfAsync(IEnumerable<string> symbols, int levels, int? updateInterval, Action<AsterOrderBookUpdate> onMessage, CancellationToken ct);

        /// <summary>
        /// Subscribe to order book difference updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#diff-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@depth[@&lt;updateInterval&gt;ms]
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="updateInterval">Update interval in milliseconds, either 100, 250 or 500</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol, int? updateInterval, Action<DataEvent<AsterOrderBookUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to order book difference updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#diff-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@depth[@&lt;updateInterval&gt;ms]
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols</param>
        /// <param name="updateInterval">Update interval in milliseconds, either 100, 250 or 500</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(IEnumerable<string> symbols, int? updateInterval, Action<DataEvent<AsterOrderBookUpdate>> onMessage, CancellationToken ct = default);
        /// <summary>
        /// Subscribe to the depth update stream in high-performance mode<br />
        /// More info about high-performance mode can be found here: <a href="https://cryptoexchange.jkorf.dev/client-libs/features/performance" />
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/websocket-market-streams/#diff-book-depth-streams" /><br />
        /// Endpoint:<br />
        /// &lt;symbol&gt;@depth[@&lt;updateInterval&gt;ms]
        /// </para>
        /// </summary>
        /// <param name="symbols">Symbols to subscribe</param>
        /// <param name="updateInterval">Update interval in milliseconds, either 100 or 1000</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected</returns>
        Task<WebSocketResult<HighPerfUpdateSubscription>> SubscribeToOrderBookUpdatesPerfAsync(IEnumerable<string> symbols, int? updateInterval, Action<AsterOrderBookUpdate> onMessage, CancellationToken ct);

        /// <summary>
        /// Subscribes to the account update stream. Listen key is automatically obtained by the client and will be renewed as needed
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/user-data-streams/#overview" /><br />
        /// Endpoint:<br />
        /// &lt;listenKey&gt;
        /// </para>
        /// </summary>
        /// <param name="onConfigUpdate">The event handler for leverage changed update</param>
        /// <param name="onMarginUpdate">The event handler for whenever a margin has changed</param>
        /// <param name="onAccountUpdate">The event handler for whenever an account update is received</param>
        /// <param name="onOrderUpdate">The event handler for whenever an order status update is received</param>
        /// <param name="onListenKeyExpired">Responds when the listen key for the stream has expired. Initiate a new instance of the stream here</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserDataUpdatesAsync(
            Action<DataEvent<AsterConfigUpdate>>? onConfigUpdate = null,
            Action<DataEvent<AsterMarginUpdate>>? onMarginUpdate = null,
            Action<DataEvent<AsterAccountUpdate>>? onAccountUpdate = null,
            Action<DataEvent<AsterOrderUpdate>>? onOrderUpdate = null,
            Action<DataEvent<AsterSocketEvent>>? onListenKeyExpired = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the account update stream. Prior to using this, the <see cref="IAsterRestClientFuturesV3ApiAccount.StartUserStreamAsync(CancellationToken)">restClient.FuturesApi.Account.StartUserStreamAsync</see> method should be called to start the stream and obtaining a listen key.
        /// <para>
        /// Docs:<br />
        /// <a href="https://asterdex.github.io/aster-api-website/futures-v3/user-data-streams/#overview" /><br />
        /// Endpoint:<br />
        /// &lt;listenKey&gt;
        /// </para>
        /// </summary>
        /// <param name="listenKey">Listen key retrieved by the <see cref="IAsterRestClientFuturesV3ApiAccount.StartUserStreamAsync(CancellationToken)">restClient.FuturesApi.Account.StartUserStreamAsync</see> method</param>
        /// <param name="onConfigUpdate">The event handler for leverage changed update</param>
        /// <param name="onMarginUpdate">The event handler for whenever a margin has changed</param>
        /// <param name="onAccountUpdate">The event handler for whenever an account update is received</param>
        /// <param name="onOrderUpdate">The event handler for whenever an order status update is received</param>
        /// <param name="onListenKeyExpired">Responds when the listen key for the stream has expired. Initiate a new instance of the stream here</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserDataUpdatesAsync(
            string listenKey,
            Action<DataEvent<AsterConfigUpdate>>? onConfigUpdate = null,
            Action<DataEvent<AsterMarginUpdate>>? onMarginUpdate = null,
            Action<DataEvent<AsterAccountUpdate>>? onAccountUpdate = null,
            Action<DataEvent<AsterOrderUpdate>>? onOrderUpdate = null,
            Action<DataEvent<AsterSocketEvent>>? onListenKeyExpired = null,
            CancellationToken ct = default);

        /// <summary>
        /// [V1] Get the shared socket requests client. For new implementations prefer using <see cref="SharedApi"/>
        /// </summary>
        public IAsterSocketClientFuturesV3ApiShared SharedClient { get; }
        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        public IAsterSocketClientFuturesV3SharedApi SharedApi { get; }
    }
}
