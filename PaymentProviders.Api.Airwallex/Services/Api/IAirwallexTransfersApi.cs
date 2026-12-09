using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexTransfersApi
{
    [Post("/api/v1/transfers/{id}/cancel")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Cancel(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/transfers/{id}/confirm_funding")]
    Task<ApiResponse<Transfer>> ConfirmFunding(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/transfers/create")]
    Task<ApiResponse<Transfer>> Create([Body] TransfersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/transfers")]
    Task<ApiResponse<CursorBasedPagedQueryResultDtoOfTransfer>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/transfers/{id}")]
    Task<ApiResponse<Transfer>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/transfers/validate")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Validate([Body] TransfersValidateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
