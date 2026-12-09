using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class BillingCustomersService
{
    private readonly AirwallexTransport _transport;

    internal BillingCustomersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Billing Customer. Creates a Billing Customer.</summary>
    public Task<AirwallexResponse<CustomerResponse>> CreateAsync(BillingCustomersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|List all Billing Customers. Retrieves a list of Billing Customers based on the query parameters.</summary>
    public Task<AirwallexResponse<CursorPaginationClientApiResponseCustomer>> ListAsync(BillingCustomersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCustomersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Retrieve Bank Transfer Instructions of a Billing Customer. Retrieves the bank transfer instructions of a Billing Customer as a read-only list, with one entry per supported currency. The list is empty until bank transfer instructions have been provisioned.</summary>
    public Task<AirwallexResponse<List<BankTransferInstructions>>> ListBankTransferInstructionsAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCustomersApi.ListBankTransferInstructions(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Billing Customer. Retrieves the details of a Billing Customer.</summary>
    public Task<AirwallexResponse<CustomerResponse>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCustomersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Update a Billing Customer. Updates a Billing Customer. Only fields provided in the request are updated, while omitted fields remain unchanged. Array fields are fully replaced if included. Set a field to null or an empty string (for strings) to clear its value.</summary>
    public Task<AirwallexResponse<CustomerResponse>> UpdateAsync(string id, BillingCustomersUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BillingCustomersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
