namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The type of cardholder.</summary>
public static class NonPciCardholderType
{
    /// <summary>A cardholder who is associated with a named individual that is a representative of your business. Can be associated with a personalized or non-personalized card.</summary>
    public const string Individual = "INDIVIDUAL";

    /// <summary>A cardholder who may be assigned to non-personalized cards only and acts as an authorized user of the card.</summary>
    public const string Delegate = "DELEGATE";
}
