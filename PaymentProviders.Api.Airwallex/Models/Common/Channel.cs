namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment channel. Default: <c>ecom</c>.</summary>
public static class Channel
{
    /// <summary>A point-of-sale (POS) transaction.</summary>
    public const string Pos = "pos";

    /// <summary>A online e-commerce transaction.</summary>
    public const string Ecom = "ecom";
}
