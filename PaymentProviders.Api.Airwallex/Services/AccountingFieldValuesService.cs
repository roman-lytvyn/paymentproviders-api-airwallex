using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class AccountingFieldValuesService
{
    private readonly AirwallexTransport _transport;

    internal AccountingFieldValuesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create an Accounting Field Value. Creates a new accounting field value for coding Airwallex Spend transactions.</summary>
    public Task<AirwallexResponse<AccountingFieldValue>> CreateAsync(AccountingFieldValuesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldValuesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Accounting Field Values. Returns accounting field values used in Airwallex Spend, filtered by the specified query parameters.</summary>
    public Task<AirwallexResponse<AccountingFieldValuePagination>> ListAsync(AccountingFieldValuesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldValuesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve an Accounting Field Value. Retrieves an existing accounting field value used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<AccountingFieldValue>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldValuesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update an Accounting Field Value. Updates an existing accounting field value used in Airwallex Spend.</summary>
    public Task<AirwallexResponse<AccountingFieldValue>> UpdateAsync(string id, AccountingFieldValuesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AccountingFieldValuesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
