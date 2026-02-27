using BlockDb.Api.Sdk.Clients.Prices.Crypto;
using BlockDb.Api.Sdk.Clients.Prices.Fiat;

namespace BlockDb.Api.Sdk.Clients.Prices;

internal sealed class PricesClient(ICryptoPricesClient crypto, IFiatPricesClient fiat) : IPricesClient
{
    public ICryptoPricesClient Crypto { get; } = crypto;
    public IFiatPricesClient Fiat { get; } = fiat;
}
