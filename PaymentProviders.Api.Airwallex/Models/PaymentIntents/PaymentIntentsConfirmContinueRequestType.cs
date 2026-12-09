namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of the continue type.</summary>
public static class PaymentIntentsConfirmContinueRequestType
{
    public const string SubmitCardPinData = "submit_card_pin_data";

    public const string VerifyMicroDeposits = "verify_micro_deposits";
}
