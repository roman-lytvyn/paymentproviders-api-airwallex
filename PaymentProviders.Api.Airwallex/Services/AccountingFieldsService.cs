using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class AccountingFieldsService
{
    private readonly AirwallexTransport _transport;

    internal AccountingFieldsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create an Accounting Field. Creates a new custom accounting field for Airwallex Spend.</summary>
    public Task<AirwallexResponse<AccountingField>> CreateAsync(AccountingFieldsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Accounting Fields. Returns custom accounting fields used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<AccountingFieldPagination>> ListAsync(AccountingFieldsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve an Accounting Field. Retrieves an existing custom accounting field used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<AccountingField>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update an Accounting Field. Updates an existing custom accounting field used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<AccountingField>> UpdateAsync(string id, AccountingFieldsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
