using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class TransactionDisputesService
{
    private readonly AirwallexTransport _transport;

    internal TransactionDisputesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>6|Cancel a Transaction Dispute. When a dispute status = SUBMITTED, the dispute can still be canceled via this API. Once the dispute status changes to IN_PROGRESS, the dispute is submitted to the card scheme by Airwallex and cannot be canceled. Relevant dispute fees may apply once the dispute status = IN_PROGRESS.</summary>
    public Task<AirwallexResponse<NonPciTransactionDispute>> CancelAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionDisputesApi.Cancel(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Transaction Dispute. Creates a dispute for a card transaction in a draft status. The dispute can be updated multiple times before submission to Airwallex for assessment. The transaction dispute object is the resource of a card transaction dispute raised to Airwallex.It contains all the information related to a dispute such as amount, status and update history.</summary>
    public Task<AirwallexResponse<NonPciTransactionDispute>> CreateAsync(TransactionDisputesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionDisputesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Transaction Disputes. Retrieve all transaction disputes. Filter for results using the parameters available.</summary>
    public Task<AirwallexResponse<NonPciQueryDispute>> ListAsync(TransactionDisputesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionDisputesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Transaction Dispute. Retrieve single transaction dispute.</summary>
    public Task<AirwallexResponse<NonPciTransactionDispute>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionDisputesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Submit a Transaction Dispute. Submit a dispute to Airwallex for review and processing. After a dispute has been submitted, its status will change to SUBMITTED.</summary>
    public Task<AirwallexResponse<NonPciTransactionDispute>> SubmitAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionDisputesApi.Submit(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Transaction Dispute. A dispute that has been created can be updated via this API. In the DRAFT status, all the fields in the dispute can be updated. Once a dispute is submitted, only new evidence or explanation can be added to the dispute.</summary>
    public Task<AirwallexResponse<NonPciTransactionDispute>> UpdateAsync(string id, TransactionDisputesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransactionDisputesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
