namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Specifies whether this card is a Single or Multiple Use card. Single Use means that the card can only be used for 1 successful debit transaction.</summary>
public static class CardsCreateRequestAuthorizationControlsAllowedTransactionCount
{
    public const string Single = "SINGLE";

    public const string Multiple = "MULTIPLE";
}
