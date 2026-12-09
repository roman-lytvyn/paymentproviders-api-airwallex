using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class ReferenceDataService
{
    private readonly AirwallexTransport _transport;

    internal ReferenceDataService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Industry Categories. Get a tree of industry categories and associated codes and questions.</summary>
    public Task<AirwallexResponse<List<IndustryCategoryV3Item>>> ListIndustryCategoriesAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReferenceDataApi.ListIndustryCategories(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Invalid Conversion Dates. Gets a list of invalid conversion dates for a specified <c>currency_pair</c>.</summary>
    public Task<AirwallexResponse<InvalidConversionDates>> ListInvalidConversionDatesAsync(string currencyPair, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReferenceDataApi.ListInvalidConversionDates(AirwallexQuery.From(null).Add("currency_pair", currencyPair).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Supported Currencies. Gets the client-specific list of currencies that can be bought or sold.</summary>
    public Task<AirwallexResponse<SupportedCurrencies>> ListSupportedCurrenciesAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReferenceDataApi.ListSupportedCurrencies(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Retrieve the Expiring Transfer or Deposit Limit. Get available transfer or deposit limit that is about to expire in the next week.</summary>
    public Task<AirwallexResponse<ExpiringQuota>> GetExpiringQuotaAsync(ReferenceDataGetExpiringQuotaOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReferenceDataApi.GetExpiringQuota(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Retrieve the Transfer or Deposit Limit. Get available transfer or deposit limit.</summary>
    public Task<AirwallexResponse<OrderQuota>> GetQuotaAsync(ReferenceDataGetQuotaOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReferenceDataApi.GetQuota(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Increase Transfer or Deposit Limit. Increase your transfer or deposit limit by providing cross-border sales order information. Before uploading, please learn about payout limits or deposit limits. Type CN_INBOUND needs to be enabled before calling this endpoint, please contact your Account Manager. You may provide up to 500 items with each request.</summary>
    public Task<AirwallexResponse<Dictionary<string, dynamic>>> UploadOrderItemsAsync(List<ReferenceDataUploadOrderItemsRequestItem> request, ReferenceDataUploadOrderItemsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReferenceDataApi.UploadOrderItems(request, AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
