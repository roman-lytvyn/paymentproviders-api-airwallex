using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class CustomersService
{
    private readonly AirwallexTransport _transport;

    internal CustomersService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Customer. Create a Customer object. We require the Customer unique identifier in the merchant's system as a mandatory field.</summary>
    public Task<AirwallexResponse<Customer>> CreateAsync(CustomersCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Generate a Client Secret for a Customer. Generate a client secret for a Customer so that the client secret can be used as HTTP header <c>client-secret</c> from client-side to create a Payment Method or list Payment Method.</summary>
    public Task<AirwallexResponse<CustomerClientSecret>> GenerateClientSecretAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.GenerateClientSecret(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Customers. List all Customers.</summary>
    public Task<AirwallexResponse<CustomersListResponse>> ListAsync(CustomersListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Customer. Retrieve a Customer by unique identifier. This unique identifier is first returned when creating a new Customer.</summary>
    public Task<AirwallexResponse<Customer>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update a Customer. Update customer's personal information. Use the Payment Methods API to update details of the attached Payment Methods.</summary>
    public Task<AirwallexResponse<Customer>> UpdateAsync(string id, CustomersUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
