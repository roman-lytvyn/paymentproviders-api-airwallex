namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The statuses of a payment intent that Airwallex documents. The list is not exhaustive: handle other values too.</summary>
public static class PaymentIntentStatus
{
	public const string RequiresPaymentMethod = "REQUIRES_PAYMENT_METHOD";

	public const string RequiresCustomerAction = "REQUIRES_CUSTOMER_ACTION";

	public const string PendingReview = "PENDING_REVIEW";

	public const string RequiresCapture = "REQUIRES_CAPTURE";

	public const string Pending = "PENDING";

	public const string Succeeded = "SUCCEEDED";

	public const string Cancelled = "CANCELLED";
}
