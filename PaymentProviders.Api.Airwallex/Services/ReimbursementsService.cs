using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ReimbursementsService
{
    private readonly AirwallexTransport _transport;

    internal ReimbursementsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>4|List all Reimbursements. List reimbursements in a specific reimbursement report.</summary>
    public Task<AirwallexResponse<ReimbursementPagination>> ListAsync(string id, ReimbursementsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.List(id, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|List all Reimbursement Reports. List reimbursement reports based on the query parameters.</summary>
    public Task<AirwallexResponse<ReimbursementReportSummaryPagination>> ListReportsAsync(ReimbursementsListReportsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.ListReports(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve a Reimbursement. Retrieves a specific reimbursement within a reimbursement report.</summary>
    public Task<AirwallexResponse<Reimbursement>> GetAsync(string id, string reimbursementId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.Get(id, reimbursementId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Reimbursement Report. Retrieves the details of an existing reimbursement report.</summary>
    public Task<AirwallexResponse<ReimbursementReportSummary>> GetReportsAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.GetReports(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Retrieve a Reimbursement Report Transfer. Retrieves the details of an existing reimbursement report transfer.</summary>
    public Task<AirwallexResponse<ReimbursementReportTransfer>> GetTransfersAsync(string id, string transferId, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.GetTransfers(id, transferId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Mark Reimbursement Report As Paid. Marks a reimbursement report as paid outside of Airwallex.</summary>
    public Task<AirwallexResponse<ReimbursementReportSummary>> SpendReportsMarkAsPaidAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.SpendReportsMarkAsPaid(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Update Reimbursement Report Sync Status. Updates the sync status of an existing reimbursement report.</summary>
    public Task<AirwallexResponse<ReimbursementReportSummary>> SpendReportsSyncAsync(string id, ReimbursementsSpendReportsSyncRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.SpendReportsSync(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Update Reimbursement Report Transfer Sync Status. Updates the sync status of an existing reimbursement report transfer.</summary>
    public Task<AirwallexResponse<ReimbursementReportTransfer>> SpendReportsTransfersSyncAsync(string id, string transferId, ReimbursementsSpendReportsTransfersSyncRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReimbursementsApi.SpendReportsTransfersSync(id, transferId, request, _transport.Headers(requestOptions), cancellationToken));
}
