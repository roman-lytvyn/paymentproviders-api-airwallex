using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PaymentConsentsService
{
    private readonly AirwallexTransport _transport;

    internal PaymentConsentsService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Payment Consent. Create a Payment Consent.</summary>
    public Task<AirwallexResponse<PaymentConsent>> CreateAsync(PaymentConsentsCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentConsentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Disable a Payment Consent. Disable a Payment Consent by unique identifier. After a Payment Consent is disabled, the status will become <c>DISABLED</c> and the Payment Consent cannot be used or updated.</summary>
    public Task<AirwallexResponse<PaymentConsent>> DisableAsync(string id, PaymentConsentsDisableRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentConsentsApi.Disable(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Payment Consents. List all Payment Consents.</summary>
    public Task<AirwallexResponse<PaymentConsentsListResponse>> ListAsync(PaymentConsentsListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentConsentsApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Payment Consent. Retrieve a Payment Consent by unique identifier.</summary>
    public Task<AirwallexResponse<PaymentConsent>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentConsentsApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Payment Consent. Update the metadata of a Payment Consent.</summary>
    public Task<AirwallexResponse<PaymentConsent>> UpdateAsync(string id, PaymentConsentsUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentConsentsApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Verify a Payment Consent. Verify the Payment Consent with the <c>payment_method</c> details (or <c>payment_method.id</c> if reusing an existing one) when the customer is ready to store payment credentials into the Payment Consent for subsequent payments. Additional customer actions might be required to complete the verification for some payment methods. In that case, <c>next_action</c> will be returned to guide you through the process and the Payment Consent <c>status</c> will be updated to <c>REQUIRES_CUSTOMER_ACTION</c>. Once the <c>status</c> becomes <c>VERIFIED</c>, the Payment Consent is ready for making subsequent payments. When verifying a Payment Consent initiated by <c>customer</c>, if an existing <c>VERIFIED</c> Payment Consent already references the provided card or bank account number, the request will be declined with <c>resource_already_exists</c> to avoid generating multiple identical Payment Consents.</summary>
    public Task<AirwallexResponse<PaymentConsent>> VerifyAsync(string id, PaymentConsentsVerifyRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentConsentsApi.Verify(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Continue To Verify a Payment Consent. Continue verify a payment Consent, required when verification method is micro-deposit. Merchants can use this api to verify the amount of micro-deposit if the payment consent wait for the verification result of micro-deposit. Micro-debit is triggered when micro-deposit is triggered, micro-debit is not part of micro-deposit verification. If micro-deposit is success and micro-debit failed, merchants can use this api to retry micro-debit.</summary>
    public Task<AirwallexResponse<PaymentConsent>> VerifyContinueAsync(string id, PaymentConsentsVerifyContinueRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentConsentsApi.VerifyContinue(id, request, _transport.Headers(requestOptions), cancellationToken));
}
