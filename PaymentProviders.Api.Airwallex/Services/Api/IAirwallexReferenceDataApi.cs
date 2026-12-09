using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexReferenceDataApi
{
    [Get("/api/v1/reference/industry_categories")]
    Task<ApiResponse<List<IndustryCategoryV3Item>>> ListIndustryCategories([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/reference/invalid_conversion_dates")]
    Task<ApiResponse<InvalidConversionDates>> ListInvalidConversionDates([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/reference/supported_currencies")]
    Task<ApiResponse<SupportedCurrencies>> ListSupportedCurrencies([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/reference/order_items/expiring_quota")]
    Task<ApiResponse<ExpiringQuota>> GetExpiringQuota([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/reference/order_items/quota")]
    Task<ApiResponse<OrderQuota>> GetQuota([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/reference/order_items/upload")]
    Task<ApiResponse<Dictionary<string, dynamic>>> UploadOrderItems([Body] List<ReferenceDataUploadOrderItemsRequestItem> request, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
