using Aster.Net.Interfaces.Clients;
using CryptoExchange.Net.OrderBook.V2;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System;

namespace Aster.Net.SymbolOrderBooks
{
    /// <summary>
    /// Client order book factory
    /// </summary>
    public class AsterClientOrderBookFactory : ClientOrderBookFactory, IClientOrderBookFactory
    {
        /// <summary>
        /// ctor
        /// </summary>
        public AsterClientOrderBookFactory(ILoggerFactory logger, IAsterSharedApiClient api) : base(logger, api)
        {
        }

        /// <inheritdoc />
        public override IClientOrderBook Create(SharedSymbol symbol, int? levels = null, ExchangeParameters? exchangeParameters = null)
        {
            var config = new BookConfig(levels, null)
            {
                SkipSequenceCheckFirstUpdateAfterSnapshotSet = true,
                MinFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(100),
                MaxFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(250),
            };
            return Create(symbol, config, exchangeParameters);
        }
    }
}
