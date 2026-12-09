using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class MerchantBrandsService
{
    private readonly AirwallexTransport _transport;

    internal MerchantBrandsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Merchant Brands. Retrieve all Merchant Brands matching (by prefix) the name provided. If no name is provided, all Merchant Brands will be returned in alphabetical order.</summary>
    public Task<AirwallexResponse<NonPciBookmarkedResultOfIssuingNonPciMerchantBrand>> ListAsync(MerchantBrandsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantBrandsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Merchant Brand. Retrieve a single merchant brand by its unique identifier.</summary>
    public Task<AirwallexResponse<NonPciMerchantBrand>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantBrandsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
