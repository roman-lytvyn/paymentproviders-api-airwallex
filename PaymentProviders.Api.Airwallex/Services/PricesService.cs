using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PricesService
{
    private readonly AirwallexTransport _transport;

    internal PricesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Price. Create a new Price object.</summary>
    public Task<AirwallexResponse<Price>> CreateAsync(PricesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PricesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Prices. Retrieves a list of Prices based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponsePrice>> ListAsync(PricesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PricesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Price. Retrieves the details of a Price object by the ID.</summary>
    public Task<AirwallexResponse<Price>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PricesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Price. Updates a Price by setting the values of the request parameters. Any parameters not provided will be left unchanged. Only fields provided in the request are updated, while omitted fields remain unchanged. Array fields are fully replaced if included. Set a field to null or an empty string (for strings) to clear its value.</summary>
    public Task<AirwallexResponse<Price>> UpdateAsync(string id, PricesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PricesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
