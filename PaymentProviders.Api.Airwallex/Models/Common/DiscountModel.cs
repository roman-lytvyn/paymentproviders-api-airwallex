namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Specified how to calculate the discount amount when applied, one of - <c>FLAT</c>: fixed amount off. - <c>PERCENTAGE</c>: percentage off.</summary>
public static class DiscountModel
{
    public const string Flat = "FLAT";

    public const string Percentage = "PERCENTAGE";
}
