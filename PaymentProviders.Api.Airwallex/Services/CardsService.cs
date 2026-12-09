using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CardsService
{
    private readonly AirwallexTransport _transport;

    internal CardsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>5|Activate a Card. Activate a physical card for card payment authorizations.</summary>
    public Task<AirwallexResponse> ActivateAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.CardsApi.Activate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Card. The card object is the actual resource associated with the card issued out by Airwallex. It holds details such as linked account, embossed name (for physical cards), shipping method and information (for physical cards), card based spend controls (eg. transaction limits, blocked merchant category codes etc.). The card object also determines who the card is for (ie for clients or their customers/employees), form factor (physical or virtual), and the number of uses (single or multiple).</summary>
    public Task<AirwallexResponse<NonPciCard>> CreateAsync(CardsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Cards. Get cards issued under an account. Will default to a 90 day period unless both *to* and *from* created_at request fields are populated.</summary>
    public Task<AirwallexResponse<CardsListResponse>> ListAsync(CardsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|List all Sensitive Card Details. Get sensitive card information for virtual cards. This endpoint will only return data for active cards.</summary>
    public Task<AirwallexResponse<PciCardPci>> ListDetailsAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.ListDetails(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|List all Card Remaining Limits. Retrieve remaining limits of a card.</summary>
    public Task<AirwallexResponse<NonPciRemainingLimits>> ListLimitsAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.ListLimits(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Provision a Card to a Digital Wallet. Provisions a card into a digital wallet for in-app (push) provisioning. Available only to accounts with white-label digital wallets enabled. The request body is wallet-specific and selected by the <c>type</c> field. The interactive form shows a single body shape, so the per-type request bodies are documented here: <c>apple_pay</c> (Apple Wallet / PassKit provisioning): - <c>device_certs</c> (array): device certificate chain, leaf certificate first - <c>nonce_signature</c> (string): signature over the nonce - <c>nonce</c> (string): one-time nonce <c>google_pay</c> (Google Pay provisioning): - <c>device_id</c> (string): stable device identifier from the Google Pay SDK - <c>client_customer_id</c> (string): wallet account holder identifier <c>samsung_pay</c> (Samsung Pay provisioning): - <c>device_id</c> (string): stable device identifier from the Samsung Pay SDK - <c>client_customer_id</c> (string): wallet account holder identifier.</summary>
    public Task<AirwallexResponse<PciApiProvisioning>> ProvisionDigitalTokenAsync(string id, CardsProvisionDigitalTokenRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.ProvisionDigitalToken(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Card. Retrieve Card details.</summary>
    public Task<AirwallexResponse<NonPciCard>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Card. Updates card details by setting the values of the included parameters. Parameters that are not included will be left unchanged.</summary>
    public Task<AirwallexResponse<NonPciCard>> UpdateAsync(string id, CardsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
