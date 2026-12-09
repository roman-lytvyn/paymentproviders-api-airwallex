using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class TaxCodesService
{
    private readonly AirwallexTransport _transport;

    internal TaxCodesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Tax Code. Creates a new tax code for coding Airwallex Spend transactions.</summary>
    public Task<AirwallexResponse<TaxCode>> CreateAsync(TaxCodesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxCodesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Tax Codes. Returns tax codes used in Airwallex Spend, filtered by the specified query parameters.</summary>
    public Task<AirwallexResponse<TaxCodePagination>> ListAsync(TaxCodesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxCodesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Tax Code. Retrieves an existing tax code used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<TaxCode>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxCodesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Tax Code. Updates an existing tax code used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<TaxCode>> UpdateAsync(string id, TaxCodesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TaxCodesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
