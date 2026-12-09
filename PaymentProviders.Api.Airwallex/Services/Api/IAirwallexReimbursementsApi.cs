using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexReimbursementsApi
{
    [Get("/api/v1/spend/reimbursement_reports/{id}/reimbursements")]
    Task<ApiResponse<ReimbursementPagination>> List(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/reimbursement_reports")]
    Task<ApiResponse<ReimbursementReportSummaryPagination>> ListReports([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/reimbursement_reports/{id}/reimbursements/{reimbursementId}")]
    Task<ApiResponse<Reimbursement>> Get(string id, string reimbursementId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/reimbursement_reports/{id}")]
    Task<ApiResponse<ReimbursementReportSummary>> GetReports(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/spend/reimbursement_reports/{id}/transfers/{transferId}")]
    Task<ApiResponse<ReimbursementReportTransfer>> GetTransfers(string id, string transferId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/reimbursement_reports/{id}/mark_as_paid")]
    Task<ApiResponse<ReimbursementReportSummary>> SpendReportsMarkAsPaid(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/reimbursement_reports/{id}/sync")]
    Task<ApiResponse<ReimbursementReportSummary>> SpendReportsSync(string id, [Body] ReimbursementsSpendReportsSyncRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/spend/reimbursement_reports/{id}/transfers/{transferId}/sync")]
    Task<ApiResponse<ReimbursementReportTransfer>> SpendReportsTransfersSync(string id, string transferId, [Body] ReimbursementsSpendReportsTransfersSyncRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
