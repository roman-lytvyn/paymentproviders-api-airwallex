namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Error code for what caused this requirement.</summary>
public static class SimulationIdRequirementErrorCode
{
    public const string AddressNotFound = "ADDRESS_NOT_FOUND";

    public const string BlurryImage = "BLURRY_IMAGE";

    public const string DataComparisonTooLow = "DATA_COMPARISON_TOO_LOW";

    public const string DocumentTypeFailed = "DOCUMENT_TYPE_FAILED";

    public const string DocumentValidationFailed = "DOCUMENT_VALIDATION_FAILED";

    public const string ExpiredDocument = "EXPIRED_DOCUMENT";

    public const string FaceMatchingFailed = "FACE_MATCHING_FAILED";

    public const string FailedToProcess = "FAILED_TO_PROCESS";

    public const string GlareImage = "GLARE_IMAGE";

    public const string Other = "OTHER";
}
