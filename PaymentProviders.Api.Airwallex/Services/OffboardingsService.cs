using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class OffboardingsService
{
    private readonly AirwallexTransport _transport;

    internal OffboardingsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create an Offboarding. Submit an offboarding request for a connected account. This creates an Airwallex Operations-owned offboarding case; it does not replace operations handling of the closure workflow. You can create an offboarding for a connected account that is not already closed or pending closure. Create Offboarding is not limited to <c>ACTIVE</c> accounts. While the offboarding case is <c>PENDING</c>, the connected account <c>status</c> does not change. After the offboarding completes successfully (<c>COMPLETED</c>), the account enters pending closure and the connected account <c>status</c> returned by the client API is <c>SUSPENDED</c> on all API versions. After a 30-day grace period the account is permanently closed; from API version <c>2026-08-21</c> that surfaces as <c>CLOSED</c> (earlier versions continue to return <c>SUSPENDED</c>). If multiple connected accounts share the same client legal entity, you cannot create an offboarding for another account under that legal entity until the existing offboarding request is completed. Use this endpoint for official account closure. To temporarily disable an account, use Suspend account instead. Balance handling during offboarding is managed by Airwallex operations and is not available through this API.</summary>
    public Task<AirwallexResponse<EmbeddedFinanceOffboarding>> CreateAsync(string accountId, OffboardingsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OffboardingsApi.Create(accountId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Offboardings. Retrieve a paginated list of offboardings for a connected account.</summary>
    public Task<AirwallexResponse<OffboardingsListResponse>> ListAsync(string accountId, OffboardingsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OffboardingsApi.List(accountId, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve an Offboarding. Retrieve details of a specific offboarding by its unique ID.</summary>
    public Task<AirwallexResponse<EmbeddedFinanceOffboarding>> GetAsync(string accountId, string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OffboardingsApi.Get(accountId, id, _transport.Headers(requestOptions), cancellationToken));
}
