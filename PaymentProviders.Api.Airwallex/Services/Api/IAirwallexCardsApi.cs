using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexCardsApi
{
    [Post("/api/v1/issuing/cards/{id}/activate")]
    Task<ApiResponse<string>> Activate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/cards/create")]
    Task<ApiResponse<NonPciCard>> Create([Body] CardsCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/cards")]
    Task<ApiResponse<CardsListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/cards/{id}/details")]
    Task<ApiResponse<PciCardPci>> ListDetails(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/cards/{id}/limits")]
    Task<ApiResponse<NonPciRemainingLimits>> ListLimits(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/cards/{id}/provision_digital_token")]
    Task<ApiResponse<PciApiProvisioning>> ProvisionDigitalToken(string id, [Body] CardsProvisionDigitalTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/issuing/cards/{id}")]
    Task<ApiResponse<NonPciCard>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/issuing/cards/{id}/update")]
    Task<ApiResponse<NonPciCard>> Update(string id, [Body] CardsUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
