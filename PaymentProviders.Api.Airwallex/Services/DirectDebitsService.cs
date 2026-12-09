using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class DirectDebitsService
{
    private readonly AirwallexTransport _transport;

    internal DirectDebitsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>3|Cancel a Direct Debit. Cancel a direct debit by transaction id.</summary>
    public Task<AirwallexResponse<bool>> CancelAsync(string transactionId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DirectDebitsApi.Cancel(transactionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|List all Direct Debits. Get list of direct debits by specifying the start and end date/time of creation. If neither from_created_date nor to_created_date are provided, direct debits within 30 days of today will be returned. If only to_created_date is provided, direct debits within 30 days of to_created_date will be returned.</summary>
    public Task<AirwallexResponse<DirectDebitsListResponse>> ListAsync(DirectDebitsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DirectDebitsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Direct Debit. Get direct debit by transaction id.</summary>
    public Task<AirwallexResponse<DirectDebit>> GetAsync(string transactionId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DirectDebitsApi.Get(transactionId, _transport.Headers(requestOptions), cancellationToken));
}
