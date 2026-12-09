using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCustomsDeclarationsApi
{
    [Post("/api/v1/pa/customs_declarations/create")]
    Task<ApiResponse<CustomsDeclaration>> Create([Body] CustomsDeclarationsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/customs_declarations/{id}/redeclare")]
    Task<ApiResponse<CustomsDeclaration>> Redeclare(string id, [Body] CustomsDeclarationsRedeclareRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/customs_declarations/{id}")]
    Task<ApiResponse<CustomsDeclaration>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/customs_declarations/{id}/update")]
    Task<ApiResponse<CustomsDeclaration>> Update(string id, [Body] CustomsDeclarationsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
