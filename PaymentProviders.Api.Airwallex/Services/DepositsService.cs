using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class DepositsService
{
    private readonly AirwallexTransport _transport;

    internal DepositsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Deposit Via Direct Debit. Deposits funds into your Airwallex account via Direct Debit from a Linked Account.</summary>
    public Task<AirwallexResponse<DepositDtoV2>> CreateAsync(DepositsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DepositsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Deposits. Returns a list of deposits made into your Airwallex wallet. You can filter the list by specifying a time period. If left unspecified or only the end date is specified, then deposits 30 days in arrears of today or the end date will be returned.</summary>
    public Task<AirwallexResponse<DepositsListResponse>> ListAsync(DepositsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DepositsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Deposit. Retrieves details of a deposit using the given deposit unique identifier.</summary>
    public Task<AirwallexResponse<DepositDtoV2>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DepositsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
