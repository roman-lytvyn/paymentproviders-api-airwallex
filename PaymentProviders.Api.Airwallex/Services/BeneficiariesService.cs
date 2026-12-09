using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using PaymentProviders.Api.Airwallex.Transport;

namespace PaymentProviders.Api.Airwallex.Services;

public sealed partial class BeneficiariesService
{
    private readonly AirwallexTransport _transport;

    internal BeneficiariesService(AirwallexTransport transport) => _transport = transport;

    /// <summary>1|Create a Beneficiary. &gt; [!INFORMATIONAL: Transfer to card is available for early access] &gt; Expect limited functionality as we continue development and build the product in partnership with early users. Reach out to your Airwallex account manager or support@airwallex.com if you would like to use this feature. Learn more about early access. Create a new beneficiary to be stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<BeneficiaryContact>> CreateAsync(BeneficiariesCreateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>7|Delete an Existing Beneficiary. Delete an existing beneficiary stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<bool>> DeleteAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>8|Retrieve the API Schema. &gt; [!INFORMATIONAL: Transfer to card is available for early access] &gt; Expect limited functionality as we continue development and build the product in partnership with early users. Reach out to your Airwallex account manager or support@airwallex.com if you would like to use this feature. Learn more about early access. API schema specifies the required fields and the corresponding field validation rules for each transfer scenario. A payment scenario is defined as a combination of the following parameters: beneficiary entity_type, bank_country_code. account_currency, and your preferred transfer_method, local_clearing_system (if applicable).</summary>
    public Task<AirwallexResponse<BeneficiariesGenerateApiSchemasResponse>> GenerateApiSchemasAsync(BeneficiariesGenerateApiSchemasRequest? request = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.GenerateApiSchemas(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>9|Retrieve the Form Schema. &gt; [!INFORMATIONAL: Transfer to card is available for early access] &gt; Expect limited functionality as we continue development and build the product in partnership with early users. Reach out to your Airwallex account manager or support@airwallex.com if you would like to use this feature. Learn more about early access. Form Schema can be used to build your own user interface to collect beneficiaries’ bank account and contact information. It specifies what UI component should be used to render a field along with the corresponding field validation rules. As all schema and field validation rules are maintained by Airwallex, no code changes will be needed on your end when there are updates.</summary>
    public Task<AirwallexResponse<BeneficiariesGenerateFormSchemasResponse>> GenerateFormSchemasAsync(BeneficiariesGenerateFormSchemasRequest? request = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.GenerateFormSchemas(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>3|List all Beneficiaries. Get list of beneficiaries with optional filters on from date/time, to date/time, names and entity type. Results are paginated, with default list limit of 50 results.</summary>
    public Task<AirwallexResponse<BeneficiariesListResponse>> ListAsync(BeneficiariesListOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.List(AirwallexQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>11|List all Supported Financial Institutions. Retrieve an array of Airwallex’s supported financial institutions for beneficiaries, which can be used to build your own interface. Specify the beneficiaries' attributes in your request, and use keyword to search and narrow down your results.</summary>
    public Task<AirwallexResponse<FinancialInstitution>> ListSupportedFinancialInstitutionsAsync(string accountCurrency, string bankCountryCode, string entityType, string transferMethod, BeneficiariesListSupportedFinancialInstitutionsOptions? options = null, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.ListSupportedFinancialInstitutions(AirwallexQuery.From(options?.ToQuery()).Add("account_currency", accountCurrency).Add("bank_country_code", bankCountryCode).Add("entity_type", entityType).Add("transfer_method", transferMethod).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>2|Retrieve a Beneficiary. Get a specific beneficiary by specifying the Airwallex <c>id</c>.</summary>
    public Task<AirwallexResponse<BeneficiaryContact>> GetAsync(string id, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>4|Update an Existing Beneficiary. Edit an existing beneficiary stored on the Airwallex platform.</summary>
    public Task<AirwallexResponse<BeneficiaryContact>> UpdateAsync(string id, BeneficiariesUpdateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>5|Validate a Beneficiary. Given a beneficiary request, validate it and return all failed fields as a 400 response. No errors will be <c>"OK"</c> as a 200 response.</summary>
    public Task<AirwallexResponse<Dictionary<string, dynamic>>> ValidateAsync(BeneficiariesValidateRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.Validate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>6|Verify a Beneficiary Account. Submit beneficiary account details to verify its existance and retreive name-matching result (where supported) across supported regions and transfer methods (see Product Docs). The results can be used to mitigate fraud and prevent failures before creating a transfer.</summary>
    public Task<AirwallexResponse<VerifyAccountApiResponseOfBeneficiaryVerifyAccount>> VerifyAccountAsync(BeneficiariesVerifyAccountRequest request, AirwallexRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BeneficiariesApi.VerifyAccount(request, _transport.Headers(requestOptions), cancellationToken));
}
