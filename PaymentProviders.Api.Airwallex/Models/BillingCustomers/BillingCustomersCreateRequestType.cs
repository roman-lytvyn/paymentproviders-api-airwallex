namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Type of the billing customer. Defaults to <c>BUSINESS</c> if <c>tax_identification_number</c> exists. Otherwise defaults to <c>INDIVIDUAL</c>.</summary>
public static class BillingCustomersCreateRequestType
{
    public const string Business = "BUSINESS";

    public const string Individual = "INDIVIDUAL";
}
