using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ActivityLogService
{
    private readonly AirwallexTransport _transport;

    internal ActivityLogService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Security Audit Logs. Use this endpoint to get a list of security audit logs of the login account. Security audit logs includes activity related to: User management actions, User login actions, API key actions, 2FA actions, Login credential changes.</summary>
    public Task<AirwallexResponse<PagedSecurityAuditLog>> ListSecurityAuditAsync(ActivityLogListSecurityAuditOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ActivityLogApi.ListSecurityAudit(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
