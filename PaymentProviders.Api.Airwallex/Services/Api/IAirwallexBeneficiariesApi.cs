using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Airwallex.Models;
using Refit;

namespace PaymentProviders.Api.Airwallex.Services.Api;

internal interface IAirwallexBeneficiariesApi
{
    [Post("/api/v1/beneficiaries/create")]
    Task<ApiResponse<BeneficiaryContact>> Create([Body] BeneficiariesCreateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/beneficiaries/{id}/delete")]
    Task<ApiResponse<bool>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/beneficiary_api_schemas/generate")]
    Task<ApiResponse<BeneficiariesGenerateApiSchemasResponse>> GenerateApiSchemas([Body] BeneficiariesGenerateApiSchemasRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/beneficiary_form_schemas/generate")]
    Task<ApiResponse<BeneficiariesGenerateFormSchemasResponse>> GenerateFormSchemas([Body] BeneficiariesGenerateFormSchemasRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/beneficiaries")]
    Task<ApiResponse<BeneficiariesListResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/beneficiary_form_schemas/supported_financial_institutions")]
    Task<ApiResponse<FinancialInstitution>> ListSupportedFinancialInstitutions([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/api/v1/beneficiaries/{id}")]
    Task<ApiResponse<BeneficiaryContact>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/beneficiaries/{id}/update")]
    Task<ApiResponse<BeneficiaryContact>> Update(string id, [Body] BeneficiariesUpdateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/beneficiaries/validate")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Validate([Body] BeneficiariesValidateRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/api/v1/beneficiaries/verify_account")]
    Task<ApiResponse<VerifyAccountApiResponseOfBeneficiaryVerifyAccount>> VerifyAccount([Body] BeneficiariesVerifyAccountRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
