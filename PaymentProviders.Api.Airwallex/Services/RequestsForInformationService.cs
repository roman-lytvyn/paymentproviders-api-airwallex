using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class RequestsForInformationService
{
    private readonly AirwallexTransport _transport;

    internal RequestsForInformationService(AirwallexTransport transport) => _transport = transport;

    /// <summary>2|List all RFIs. Returns a list of RFIs raised for your Airwallex account, sorted by the RFI creation date in descending order.</summary>
    public Task<AirwallexResponse<PagedRfiSessionQueryResult>> ListRfiAsync(RequestsForInformationListRfiOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RequestsForInformationApi.ListRfi(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|Respond to an RFI. Allows you to respond to an RFI request by providing the required answers.</summary>
    public Task<AirwallexResponse<RfiSession>> RespondAsync(string id, RequestsForInformationRespondRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RequestsForInformationApi.Respond(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>1|Retrieve an RFI. Retrieves details of an RFI using the given RFI unique identifier.</summary>
    public Task<AirwallexResponse<RfiSession>> GetRfiAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RequestsForInformationApi.GetRfi(id, _transport.Headers(requestOptions), cancellationToken));
}
