namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of identification being provided.</summary>
public static class CardholdersCreateRequestIndividualIdentificationType
{
    public const string Passport = "PASSPORT";

    public const string DriversLicense = "DRIVERS_LICENSE";

    public const string IdCard = "ID_CARD";
}
