using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexBillingCustomersApi
{
    [Post("/api/v1/billing/billing_customers/create")]
    Task<ApiResponse<CustomerResponse>> Create([Body] BillingCustomersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/billing_customers")]
    Task<ApiResponse<CursorPaginationClientApiResponseCustomer>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/billing_customers/{id}/bank_transfer_instructions")]
    Task<ApiResponse<List<BankTransferInstructions>>> ListBankTransferInstructions(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/billing/billing_customers/{id}")]
    Task<ApiResponse<CustomerResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/billing/billing_customers/{id}/update")]
    Task<ApiResponse<CustomerResponse>> Update(string id, [Body] BillingCustomersUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
