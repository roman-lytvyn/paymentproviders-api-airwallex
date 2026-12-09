namespace PaymentProviders.Api.Airwallex.Models;

public static class NonPciCardProgramPurpose
{
    /// <summary>A card used for personal purposes backed by funding belonging to an individual.</summary>
    public const string Consumer = "CONSUMER";

    /// <summary>A card used for business purposes backed by funding belonging to a business.</summary>
    public const string Commercial = "COMMERCIAL";
}
