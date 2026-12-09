using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class TransfersService
{
    private readonly AirwallexTransport _transport;

    internal TransfersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>6|Cancel a Transfer. Cancel a transfer by specifying the <c>id</c>.</summary>
    public Task<AirwallexResponse<Dictionary<string, dynamic>>> CancelAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Cancel(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Confirm Funding for a Transfer. Confirm funding of a transfer under the post-funding settlement model by specifying the <c>id</c>. The funding status of this transfer will transition from <c>REQUIRES_FUNDING_CONFIRMATION</c> to <c>SCHEDULED</c> accordingly.</summary>
    public Task<AirwallexResponse<Transfer>> ConfirmFundingAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.ConfirmFunding(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Create a Transfer. &gt; [!INFORMATIONAL: Transfer to card is available for early access] &gt; Expect limited functionality as we continue development and build the product in partnership with early users. Reach out to your Airwallex account manager or support@airwallex.com if you would like to use this feature. Learn more about early access. Create a new transfer to a beneficiary. The transfer can either include an underlying conversion when the transfer currency varies from the source currency, or will not include a conversion when the transfer currency and source currency match. We have created a dynamic schema that will return required fields based on some key criteria that we need to determine the destination of the transfer and the route it will take to reach that destination. Transfer Fee By default, payer is responsible for the transfer fee but may be passed onto the beneficiary by setting <c>fee_paid_by</c> to <c>BENEFICIARY</c>. The <c>fee_paid_by</c> flag affects the total amount the payer has to pay, and the amount the beneficiary receives. The fee component is calculated by the system and is communicated back via <c>fee_currency</c> and <c>fee_amount</c> in the API response. The actual amounts both parties pay and receive are represented by <c>amount_payer_pays</c> and <c>amount_beneficiary_receives</c> respectively. Approvals Creating a transfer to be submitted for approval is available upon request. When a transfer including a conversion is submitted for approval, values for <c>amount_beneficiary_receives</c>, <c>amount_payer_pays</c>, <c>fee_amount</c>, <c>transfer_amount</c> and <c>source_amount</c> in the response are tentative based on the exchange rate at the time of creation until the transfer status changes to <c>SCHEDULED</c>, at which point the exchange rate is confirmed. When the transfer status transitions to <c>SCHEDULED</c>, if the <c>transfer_date</c> is a past date, its value will get updated.</summary>
    public Task<AirwallexResponse<Transfer>> CreateAsync(TransfersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Transfers. Get list of transfers from a specified creation date/time, with optional filters on end creation date/time, buy/sell currency and status. Alternatively, one or neither of the *from* or *to* created_at request fields needs to be populated. In the event that neither or only the to created_at fields are populated, then transfers 30 days in arrears of today or the *to* created_at date will be returned.</summary>
    public Task<AirwallexResponse<CursorBasedPagedQueryResultDtoOfTransfer>> ListAsync(TransfersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Transfer. Get a specific transfer by specifying the Airwallex <c>id</c>.</summary>
    public Task<AirwallexResponse<Transfer>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Validate a Transfer. Given a transfer request, validate it and return all failed fields as a 400 response. No errors will be <c>"OK"</c> as a 200 response.</summary>
    public Task<AirwallexResponse<Dictionary<string, dynamic>>> ValidateAsync(TransfersValidateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransfersApi.Validate(request, _transport.Headers(requestOptions), cancellationToken));
}
