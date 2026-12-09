using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class PayersService
{
    private readonly AirwallexTransport _transport;

    internal PayersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Payer. Create a new payer to be stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<PayerContact>> CreateAsync(PayersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Delete an Existing Payer. Delete an existing payer stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<bool>> DeleteAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayersApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Payers. Get list of payers with optional filters on from date/time, to date/time, names and entity type. Results are paginated, with default list limit of 50 results.</summary>
    public Task<AirwallexResponse<PayersListResponse>> ListAsync(PayersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Payer. Get a specific payer by specifying the Airwallex payer_id.</summary>
    public Task<AirwallexResponse<PayerContact>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Retrieve the Payer Schema. Given a partial payer request, return a dynamic schema of all fields. Can be used to generate a dynamic payer form user interface. [beta]: This is a new endpoint with significant complexity, so the experience of integrating with it will be improved as we obtain more feedback. It is ready for production use, and is currently used internally by Airwallex for our Webapp beneficiary form and dynamic schema documentation. Please get in touch with our support team if you'd like to know more.</summary>
    public Task<AirwallexResponse<SchemaResult>> SchemaAsync(PayersSchemaRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayersApi.Schema(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update an Existing Payer. Edit an existing payer stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<PayerContact>> UpdateAsync(string id, PayersUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Validate a Payer. Given a payer request, validate it and return all failed fields as a 400 response. No errors will be <c>OK</c> as a 200 response.</summary>
    public Task<AirwallexResponse<Dictionary<string, dynamic>>> ValidateAsync(PayersValidateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayersApi.Validate(request, _transport.Headers(requestOptions), cancellationToken));
}
