using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ProductsService
{
    private readonly AirwallexTransport _transport;

    internal ProductsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Product. Creates a new Product object.</summary>
    public Task<AirwallexResponse<ProductResponse>> CreateAsync(ProductsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Products. Retrieves a list of Products based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseProduct>> ListAsync(ProductsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Product. Retrieves the product details by the ID.</summary>
    public Task<AirwallexResponse<ProductResponse>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Product. Updates a Product. Only fields provided in the request are updated, while omitted fields remain unchanged. Array fields are fully replaced if included. Set a field to null or an empty string (for strings) to clear its value.</summary>
    public Task<AirwallexResponse<ProductResponse>> UpdateAsync(string id, ProductsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
