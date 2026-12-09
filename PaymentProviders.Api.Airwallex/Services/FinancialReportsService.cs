using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class FinancialReportsService
{
    private readonly AirwallexTransport _transport;

    internal FinancialReportsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Financial Report. Create a balance activity, transaction reconciliation, or settlement report.</summary>
    public Task<AirwallexResponse<CoreBankingFinancialReportRes>> CreateAsync(FinancialReportsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FinancialReportsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Financial Reports. Get list of previously generated balance activity, transaction reconciliation, settlement, account statement, and aggregated settlement reports.</summary>
    public Task<AirwallexResponse<FinancialReportsListResponse>> ListAsync(FinancialReportsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FinancialReportsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Retrieve a Contents of a Financial Report. Download a previously generated balance activity, transaction reconciliation, settlement or aggregated settlement reports.</summary>
    public Task<AirwallexResponse<byte[]>> ListContentAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendBytesAsync(_transport.FinancialReportsApi.ListContent(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Financial Report. Get a single generated balance activity, transaction reconciliation, settlement or aggregated settlement report.</summary>
    public Task<AirwallexResponse<CoreBankingFinancialReportRes>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FinancialReportsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
