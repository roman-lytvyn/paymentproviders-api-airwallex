using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class SettlementsService
{
    private readonly AirwallexTransport _transport;

    internal SettlementsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all Settlements. Get list of settlements that contributed to the Airwallex account balance from a specified settled date, with optional filters on end settled date, currency and status.</summary>
    public Task<AirwallexResponse<SettlementsListResponse>> ListAsync(string currency, string fromSettledAt, string status, string toSettledAt, SettlementsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.List(AirwallexQuery.From(options?.ToQuery()).Add("currency", currency).Add("from_settled_at", fromSettledAt).Add("status", status).Add("to_settled_at", toSettledAt).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Retrieve a Settlement Report. Get a single batch settlement report by specifying the Airwallex settlement batch unique identifier.</summary>
    public Task<AirwallexResponse<PaymentAcceptanceFinancialSettlementReport>> ListReportAsync(string id, SettlementsListReportOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.ListReport(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Settlement. Get a specific settlement detail by specifying the Airwallex settlement unique identifier.</summary>
    public Task<AirwallexResponse<PaymentAcceptanceFinancialSettlement>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SettlementsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
