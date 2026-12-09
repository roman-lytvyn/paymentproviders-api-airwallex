using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Terms to specify how this Payment Consent will be used.</summary>
public class PaymentIntentsConfirmRequestExternalRecurringDataTermsOfUse
{
    /// <summary>The granularity per billing cycle. Required when payment_schedule.period_unit is WEEK, MONTH, or YEAR. (e.g. charge_day_per_billing_cycle= 5, payment_schedule.period_unit = MONTH, payment_schedule.period = 1 if collect payment on the 5th of each month).</summary>
    [JsonProperty("billing_cycle_charge_day")]
    public long? BillingCycleChargeDay { get; set; }

    /// <summary>End date to expect payment request.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>The first payment. It could include the costs associated with the first debited amount.Optional if payment agreement type is <c>VARIABLE</c>.</summary>
    [JsonProperty("first_payment_amount")]
    public decimal? FirstPaymentAmount { get; set; }

    /// <summary>The fixed payment amount that can be charged for a single payment.Required if payment agreement type is <c>FIXED</c>.</summary>
    [JsonProperty("fixed_payment_amount")]
    public decimal? FixedPaymentAmount { get; set; }

    /// <summary>The maximum payment amount that can be charged for a single payment.Optional if payment agreement type is <c>VARIABLE</c>.</summary>
    [JsonProperty("max_payment_amount")]
    public decimal? MaxPaymentAmount { get; set; }

    /// <summary>The minimum payment amount that can be charged for a single payment.Optional if payment agreement type is <c>VARIABLE</c>.</summary>
    [JsonProperty("min_payment_amount")]
    public decimal? MinPaymentAmount { get; set; }

    /// <summary>The agreed type of amounts for subsequent payment. Should be one of <c>FIXED</c>, <c>VARIABLE</c>. - FIXED: payment amount is fixed. A specific amount is required. - VARIABLE: payment amount is variable at each collection. A max limit is recommended.</summary>
    [JsonProperty("payment_amount_type")]
    public string? PaymentAmountType { get; set; }

    /// <summary>The currency of this payment. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("payment_currency")]
    public string? PaymentCurrency { get; set; }

    [JsonProperty("payment_schedule")]
    public PaymentIntentsConfirmRequestExternalRecurringDataTermsOfUsePaymentSchedule? PaymentSchedule { get; set; }

    /// <summary>Start date to expect payment request.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>The total number of billing cycles. For example, the mandate will last for 1 year if <c>total_billing_cycles</c>=12, <c>payment_schedule.period</c>=1 and <c>payment_schedule.period_unit</c>=MONTH if the <c>merchant_trigger_reason</c> is <c>scheduled</c>. Merchant can bill customers 12 times when <c>total_billing_cycles</c>=12 if the <c>merchant_trigger_reason</c> is <c>unscheduled</c>The mandate will continue indefinitely if total_billing_cycles is null.</summary>
    [JsonProperty("total_billing_cycles")]
    public long? TotalBillingCycles { get; set; }
}
