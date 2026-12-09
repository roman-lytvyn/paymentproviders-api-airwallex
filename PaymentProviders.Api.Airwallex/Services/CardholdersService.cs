using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CardholdersService
{
    private readonly AirwallexTransport _transport;

    internal CardholdersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Cardholder. Cardholders are an authorized representative of your business. Two types of cardholder are permissible, Individual and Delegate. <c>INDIVIDUAL</c>: A cardholder who is associated with a named individual that is a representative of your business. Can be associated with a personalized or non-personalized card. <c>DELEGATE</c>: A cardholder who may be assigned to non-personalized cards only and acts as an authorized user of the card. Any cards attached to delegate cardholders are associated with the name of your business. Creation of cardholders involves passing a name screening process which requires some basic details about the cardholder.</summary>
    public Task<AirwallexResponse<NonPciCardholder>> CreateAsync(CardholdersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardholdersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Delete a Cardholder. Deletes the cardholder with the corresponding unique identifier. Deleting the cardholder will also cause all employee cards that are linked to the cardholder to also be closed.</summary>
    public Task<AirwallexResponse<NonPciDeleteCardholder>> DeleteAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardholdersApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Cardholders. Get all cardholders created within an account.</summary>
    public Task<AirwallexResponse<CardholdersListResponse>> ListAsync(CardholdersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardholdersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve the Cardholder Details. Retrieve details for a cardholder.</summary>
    public Task<AirwallexResponse<NonPciCardholder>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardholdersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Cardholder. Update a cardholder with selected information. All fields are optional, and only those provided will be updated. If a composite object, e.g. <c>name</c> is provided, then all of its child fields must be provided and valid. Updating the cardholder may re-trigger the name screening process.</summary>
    public Task<AirwallexResponse<NonPciCardholder>> UpdateAsync(string id, CardholdersUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CardholdersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
