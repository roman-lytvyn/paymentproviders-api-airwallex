using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexTransactionDisputesApi
{
    [Post("/api/v1/issuing/transaction_disputes/{id}/cancel")]
    Task<ApiResponse<NonPciTransactionDispute>> Cancel(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/transaction_disputes/create")]
    Task<ApiResponse<NonPciTransactionDispute>> Create([Body] TransactionDisputesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/transaction_disputes")]
    Task<ApiResponse<NonPciQueryDispute>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/transaction_disputes/{id}")]
    Task<ApiResponse<NonPciTransactionDispute>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/transaction_disputes/{id}/submit")]
    Task<ApiResponse<NonPciTransactionDispute>> Submit(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/transaction_disputes/{id}/update")]
    Task<ApiResponse<NonPciTransactionDispute>> Update(string id, [Body] TransactionDisputesUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
