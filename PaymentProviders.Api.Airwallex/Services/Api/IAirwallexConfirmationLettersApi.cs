using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexConfirmationLettersApi
{
    [Post("/api/v1/confirmation_letters/create")]
    Task<ApiResponse<string>> Create([Body] ConfirmationLettersCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
