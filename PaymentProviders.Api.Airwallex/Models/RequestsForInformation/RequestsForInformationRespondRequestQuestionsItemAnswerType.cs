namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The type of response to the question.</summary>
public static class RequestsForInformationRespondRequestQuestionsItemAnswerType
{
    public const string Text = "TEXT";

    public const string Attachment = "ATTACHMENT";

    public const string IdentityDocument = "IDENTITY_DOCUMENT";

    public const string Confirmation = "CONFIRMATION";

    public const string Liveness = "LIVENESS";

    public const string Address = "ADDRESS";
}
