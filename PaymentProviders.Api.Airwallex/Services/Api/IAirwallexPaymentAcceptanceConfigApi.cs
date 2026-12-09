using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexPaymentAcceptanceConfigApi
{
    [Post("/api/v1/pa/config/applepay/registered_domains/add_items")]
    Task<ApiResponse<ApplePayRegisteredDomains>> ApplepayRegisteredDomainsAddItems([Body] PaymentAcceptanceConfigApplepayRegisteredDomainsAddItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/pa/config/applepay/registered_domains/remove_items")]
    Task<ApiResponse<ApplePayRegisteredDomains>> ApplepayRegisteredDomainsRemoveItems([Body] PaymentAcceptanceConfigApplepayRegisteredDomainsRemoveItemsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/config/applepay/registered_domains")]
    Task<ApiResponse<ApplePayRegisteredDomains>> ListApplepayRegisteredDomains([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/config/banks")]
    Task<ApiResponse<PaymentAcceptanceConfigListBanksResponse>> ListBanks([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/config/convertible_shopper_currencies")]
    Task<ApiResponse<ConvertibleShopperCurrencies>> ListConvertibleShopperCurrencies([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/config/payment_method_types")]
    Task<ApiResponse<PaymentAcceptanceConfigListMethodTypesResponse>> ListMethodTypes([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/pa/config/reserve_plan")]
    Task<ApiResponse<ReservePlan>> GetReservePlan([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
