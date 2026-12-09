using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentAcceptanceConfigService
{
    private readonly AirwallexTransport _transport;

    internal PaymentAcceptanceConfigService(AirwallexTransport transport) => _transport = transport;

    /// <summary>5|Add Apple Pay Domains. Register one or more web domains to Apple Pay.</summary>
    public Task<AirwallexResponse<ApplePayRegisteredDomains>> ApplepayRegisteredDomainsAddItemsAsync(PaymentAcceptanceConfigApplepayRegisteredDomainsAddItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAcceptanceConfigApi.ApplepayRegisteredDomainsAddItems(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Remove Apple Pay Domains. Remove one or more registered web domains from Apple Pay.</summary>
    public Task<AirwallexResponse<ApplePayRegisteredDomains>> ApplepayRegisteredDomainsRemoveItemsAsync(PaymentAcceptanceConfigApplepayRegisteredDomainsRemoveItemsRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAcceptanceConfigApi.ApplepayRegisteredDomainsRemoveItems(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|List all Apple Pay Domains. Get all the web domains registered in Apple Pay.</summary>
    public Task<AirwallexResponse<ApplePayRegisteredDomains>> ListApplepayRegisteredDomainsAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAcceptanceConfigApi.ListApplepayRegisteredDomains(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Available Bank Names. Some payment method types such as <c>online_banking</c> require the <c>bank_name</c> to be filled when confirming a Payment Intent. You may call this API to retrieve a list of available banks and let the shopper choose one before confirming a Payment Intent. Refer to confirm.</summary>
    public Task<AirwallexResponse<PaymentAcceptanceConfigListBanksResponse>> ListBanksAsync(string paymentMethodType, PaymentAcceptanceConfigListBanksOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAcceptanceConfigApi.ListBanks(AirwallexQuery.From(options?.ToQuery()).Add("payment_method_type", paymentMethodType).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|List all Convertible Shopper Currencies. Retrieves a list of shopper currencies enabled for creating a conversion quote, which can be used as selectable options for payment currency conversion.</summary>
    public Task<AirwallexResponse<ConvertibleShopperCurrencies>> ListConvertibleShopperCurrenciesAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAcceptanceConfigApi.ListConvertibleShopperCurrencies(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|List all Available Payment Method Types. Retrieve configuration for available payment method types with different transaction modes. Note that the payment method types can be duplicate when it supports different transaction modes. A transaction mode refer to how merchant trigger transactions. It can be one-off and recurring. For oneoff, refer to Payment Intent API. For recurring, refer to Payment Consent API.</summary>
    public Task<AirwallexResponse<PaymentAcceptanceConfigListMethodTypesResponse>> ListMethodTypesAsync(PaymentAcceptanceConfigListMethodTypesOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAcceptanceConfigApi.ListMethodTypes(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve the Current Reserve Plan. Retrieves reserve plan configuration details for your Airwallex account.</summary>
    public Task<AirwallexResponse<ReservePlan>> GetReservePlanAsync(AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentAcceptanceConfigApi.GetReservePlan(_transport.Headers(requestOptions), cancellationToken));
}
