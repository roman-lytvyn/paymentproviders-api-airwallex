using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentDisputesService
{
    private readonly AirwallexTransport _transport;

    internal PaymentDisputesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>4|Accept a Payment Dispute. Accept a Payment Dispute. When a Payment Dispute is under status <c>REQUIRES_RESPONSE</c>, you can accept it to avoid further escalation and fees. Accepting the dispute during <c>RFI</c> stage will trigger a full refund. The refund amount and reason can be customized by populating the <c>refund</c> field.</summary>
    public Task<AirwallexResponse<PaymentDispute>> AcceptAsync(string id, PaymentDisputesAcceptRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentDisputesApi.Accept(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Challenge a Payment Dispute. Challenge a Payment Dispute. When you receive a Payment Dispute in Chargeback or RFI stage with <c>REQUIRES_RESPONSE</c> status then you can further challenge the Payment Dispute. Challenge response should include at least one of the recommended evidence document types attached, please use File Service to upload files and refer to it under <c>supporting_documents</c>. There are different suggested information sections in different stages, please check if the section is applicable before submission.</summary>
    public Task<AirwallexResponse<PaymentDispute>> ChallengeAsync(string id, PaymentDisputesChallengeRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentDisputesApi.Challenge(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|List all Payment Disputes. List all Payment Disputes using stage, status, reason code, due date, created time or updated time.</summary>
    public Task<AirwallexResponse<PageResponseDTOOfPaymentAcceptancePaymentDispute>> ListAsync(PaymentDisputesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentDisputesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|List all Related Payment Intents. Get related payment intents for a Payment Dispute. Only applicable when the dispute reason type is <c>FRAUDULENT</c> or <c>DUPLICATE_CHARGE</c>.</summary>
    public Task<AirwallexResponse<PageResponseDTOOfPaymentAcceptanceRelatedOrder>> ListRelatedIntentsAsync(string id, PaymentDisputesListRelatedIntentsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentDisputesApi.ListRelatedIntents(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Payment Dispute. Retrieve Payment Dispute information using Payment Dispute unique identifier.</summary>
    public Task<AirwallexResponse<PaymentDispute>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentDisputesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Update a Payment Dispute. Update a Payment Dispute by ID. Currently only the <c>metadata</c> field can be updated.</summary>
    public Task<AirwallexResponse<PaymentDispute>> UpdateAsync(string id, PaymentDisputesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentDisputesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
