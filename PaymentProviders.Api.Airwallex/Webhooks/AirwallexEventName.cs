namespace PaymentProviders.Api.Airwallex.Webhooks;

/// <summary>The names of the events Airwallex sends in a webhook, as in <see cref="AirwallexWebhookEvent.Name"/>.</summary>
public static class AirwallexEventName
{
	public const string AccountActionRequired = "account.action_required";

	public const string AccountActive = "account.active";

	public const string AccountClosed = "account.closed";

	public const string AccountConnected = "account.connected";

	public const string AccountDormant = "account.dormant";

	public const string AccountOffboardingCancelled = "account.offboarding.cancelled";

	public const string AccountOffboardingCompleted = "account.offboarding.completed";

	public const string AccountOffboardingPending = "account.offboarding.pending";

	public const string AccountSubmitted = "account.submitted";

	public const string AccountSuspended = "account.suspended";

	public const string AccountAmendmentApproved = "account_amendment.approved";

	public const string AccountAmendmentPending = "account_amendment.pending";

	public const string AccountAmendmentRejected = "account_amendment.rejected";

	public const string AccountCapabilityDisabled = "account_capability.disabled";

	public const string AccountCapabilityEnabled = "account_capability.enabled";

	public const string AccountCapabilityModified = "account_capability.modified";

	public const string AccountCapabilityPending = "account_capability.pending";

	public const string AutoPaymentExecuteFail = "auto.payment.execute.fail";

	public const string AutoPaymentExecuteSuccess = "auto.payment.execute.success";

	public const string AutoPaymentWillExpire = "auto.payment.will.expire";

	public const string BalanceAdjustment = "balance.adjustment";

	public const string BalanceGaTopUp = "balance.ga.top_up";

	public const string BalanceVaTopUp = "balance.va.top_up";

	public const string BillingCheckoutCancelled = "billing_checkout.cancelled";

	public const string BillingCheckoutCompleted = "billing_checkout.completed";

	public const string BillingCheckoutCreated = "billing_checkout.created";

	public const string BillingTransactionCancelled = "billing_transaction.cancelled";

	public const string BillingTransactionCreated = "billing_transaction.created";

	public const string BillingTransactionFailed = "billing_transaction.failed";

	public const string BillingTransactionSucceeded = "billing_transaction.succeeded";

	public const string ChargeFailed = "charge.failed";

	public const string ChargeNew = "charge.new";

	public const string ChargePending = "charge.pending";

	public const string ChargeSettled = "charge.settled";

	public const string ChargeSuspended = "charge.suspended";

	public const string CheckoutSessionCancelled = "checkout_session.cancelled";

	public const string CheckoutSessionCompleted = "checkout_session.completed";

	public const string CheckoutSessionCreated = "checkout_session.created";

	public const string ConnectedAccountTransferFailed = "connected_account_transfer.failed";

	public const string ConnectedAccountTransferNew = "connected_account_transfer.new";

	public const string ConnectedAccountTransferPending = "connected_account_transfer.pending";

	public const string ConnectedAccountTransferSettled = "connected_account_transfer.settled";

	public const string ConnectedAccountTransferSuspended = "connected_account_transfer.suspended";

	public const string ConversionCancelled = "conversion.cancelled";

	public const string ConversionOverdue = "conversion.overdue";

	public const string ConversionScheduled = "conversion.scheduled";

	public const string ConversionSettled = "conversion.settled";

	public const string CreditNoteCreated = "credit_note.created";

	public const string CreditNoteFinalized = "credit_note.finalized";

	public const string CreditNoteVoided = "credit_note.voided";

	public const string CustomerCreated = "customer.created";

	public const string CustomerUpdated = "customer.updated";

	public const string CustomerBalanceTransactionAppliedToPayment = "customer_balance_transaction.applied_to_payment";

	public const string CustomerBalanceTransactionBankTransferFailed = "customer_balance_transaction.bank_transfer.failed";

	public const string CustomerBalanceTransactionBankTransferPendingReview = "customer_balance_transaction.bank_transfer.pending_review";

	public const string CustomerBalanceTransactionBankTransferReceived = "customer_balance_transaction.bank_transfer.received";

	public const string CustomerBalanceTransactionBankTransferSucceeded = "customer_balance_transaction.bank_transfer.succeeded";

	public const string CustomerBalanceTransactionBankTransferReversalCreated = "customer_balance_transaction.bank_transfer_reversal.created";

	public const string CustomerBalanceTransactionBankTransferReversalFailed = "customer_balance_transaction.bank_transfer_reversal.failed";

	public const string CustomerBalanceTransactionBankTransferReversalPendingReview = "customer_balance_transaction.bank_transfer_reversal.pending_review";

	public const string CustomerBalanceTransactionBankTransferReversalSucceeded = "customer_balance_transaction.bank_transfer_reversal.succeeded";

	public const string DepositPending = "deposit.pending";

	public const string DepositRejected = "deposit.rejected";

	public const string DepositReversed = "deposit.reversed";

	public const string DepositSettled = "deposit.settled";

	public const string DirectDebitCreated = "direct_debit.created";

	public const string DirectDebitInReview = "direct_debit.in_review";

	public const string DirectDebitPending = "direct_debit.pending";

	public const string DirectDebitRejected = "direct_debit.rejected";

	public const string DirectDebitReturned = "direct_debit.returned";

	public const string DirectDebitSettled = "direct_debit.settled";

	public const string FundsSplitCreated = "funds_split.created";

	public const string FundsSplitFailed = "funds_split.failed";

	public const string FundsSplitReleased = "funds_split.released";

	public const string FundsSplitSettled = "funds_split.settled";

	public const string GlobalAccountActive = "global_account.active";

	public const string GlobalAccountAliasActive = "global_account.alias.active";

	public const string GlobalAccountAliasCancelled = "global_account.alias.cancelled";

	public const string GlobalAccountAliasFailed = "global_account.alias.failed";

	public const string GlobalAccountAliasPorted = "global_account.alias.ported";

	public const string GlobalAccountAliasRequiresAction = "global_account.alias.requires_action";

	public const string GlobalAccountAliasSuspended = "global_account.alias.suspended";

	public const string GlobalAccountClosed = "global_account.closed";

	public const string GlobalAccountFailed = "global_account.failed";

	public const string InvoiceCreated = "invoice.created";

	public const string InvoiceFinalized = "invoice.finalized";

	public const string InvoicePaymentPaid = "invoice.payment.paid";

	public const string InvoiceUpdated = "invoice.updated";

	public const string InvoiceVoided = "invoice.voided";

	public const string Issuing3dsNotificationStepupOtp = "issuing.3ds_notification.stepup_otp";

	public const string IssuingCardActive = "issuing.card.active";

	public const string IssuingCardBlocked = "issuing.card.blocked";

	public const string IssuingCardClosed = "issuing.card.closed";

	public const string IssuingCardExpired = "issuing.card.expired";

	public const string IssuingCardFailed = "issuing.card.failed";

	public const string IssuingCardInactive = "issuing.card.inactive";

	public const string IssuingCardLost = "issuing.card.lost";

	public const string IssuingCardLowRemainingTransactionLimit = "issuing.card.low_remaining_transaction_limit";

	public const string IssuingCardModified = "issuing.card.modified";

	public const string IssuingCardPending = "issuing.card.pending";

	public const string IssuingCardStolen = "issuing.card.stolen";

	public const string IssuingCardNotificationCreated = "issuing.card_notification.created";

	public const string IssuingCardNotificationPhysicalActivated = "issuing.card_notification.physical_activated";

	public const string IssuingCardTransactionAuthorized = "issuing.card_transaction.authorized";

	public const string IssuingCardTransactionCleared = "issuing.card_transaction.cleared";

	public const string IssuingCardTransactionDeclined = "issuing.card_transaction.declined";

	public const string IssuingCardTransactionExpired = "issuing.card_transaction.expired";

	public const string IssuingCardTransactionModified = "issuing.card_transaction.modified";

	public const string IssuingCardTransactionReversed = "issuing.card_transaction.reversed";

	public const string IssuingCardTransactionVerified = "issuing.card_transaction.verified";

	public const string IssuingCardTransactionEventEnriched = "issuing.card_transaction_event.enriched";

	public const string IssuingCardTransactionEventFailed = "issuing.card_transaction_event.failed";

	public const string IssuingCardTransactionEventSuccess = "issuing.card_transaction_event.success";

	public const string IssuingCardTransactionLifecycleCreated = "issuing.card_transaction_lifecycle.created";

	public const string IssuingCardTransactionLifecycleModified = "issuing.card_transaction_lifecycle.modified";

	public const string IssuingCardholderDeleted = "issuing.cardholder.deleted";

	public const string IssuingCardholderDisabled = "issuing.cardholder.disabled";

	public const string IssuingCardholderIncomplete = "issuing.cardholder.incomplete";

	public const string IssuingCardholderPending = "issuing.cardholder.pending";

	public const string IssuingCardholderReady = "issuing.cardholder.ready";

	public const string IssuingDigitalWalletNotificationAbandonedProvisioning = "issuing.digital_wallet_notification.abandoned_provisioning";

	public const string IssuingDigitalWalletNotificationPaymentReminder = "issuing.digital_wallet_notification.payment_reminder";

	public const string IssuingDigitalWalletNotificationTokenActivated = "issuing.digital_wallet_notification.token_activated";

	public const string IssuingDigitalWalletNotificationTokenActivatedSms = "issuing.digital_wallet_notification.token_activated_sms";

	public const string IssuingDigitalWalletNotificationTokenProvisioningOtp = "issuing.digital_wallet_notification.token_provisioning_otp";

	public const string IssuingDigitalWalletNotificationWalletAvailable = "issuing.digital_wallet_notification.wallet_available";

	public const string IssuingDigitalWalletTokenCreated = "issuing.digital_wallet_token.created";

	public const string IssuingDigitalWalletTokenProvisionAttempted = "issuing.digital_wallet_token.provision_attempted";

	public const string IssuingDigitalWalletTokenUpdated = "issuing.digital_wallet_token.updated";

	public const string IssuingReissueSucceeded = "issuing.reissue.succeeded";

	public const string IssuingTransactionDisputeAccepted = "issuing.transaction_dispute.accepted";

	public const string IssuingTransactionDisputeCancelled = "issuing.transaction_dispute.cancelled";

	public const string IssuingTransactionDisputeCreated = "issuing.transaction_dispute.created";

	public const string IssuingTransactionDisputeExpired = "issuing.transaction_dispute.expired";

	public const string IssuingTransactionDisputeLost = "issuing.transaction_dispute.lost";

	public const string IssuingTransactionDisputeModified = "issuing.transaction_dispute.modified";

	public const string IssuingTransactionDisputeRejected = "issuing.transaction_dispute.rejected";

	public const string IssuingTransactionDisputeSubmitted = "issuing.transaction_dispute.submitted";

	public const string IssuingTransactionDisputeWon = "issuing.transaction_dispute.won";

	public const string LinkedAccountFailed = "linked_account.failed";

	public const string LinkedAccountProcessing = "linked_account.processing";

	public const string LinkedAccountRequiresAction = "linked_account.requires_action";

	public const string LinkedAccountSucceeded = "linked_account.succeeded";

	public const string LinkedAccountSuspended = "linked_account.suspended";

	public const string PaymentBankStatementsFile = "payment.bank.statements.file";

	public const string PaymentAttemptAuthenticationFailed = "payment_attempt.authentication_failed";

	public const string PaymentAttemptAuthenticationRedirected = "payment_attempt.authentication_redirected";

	public const string PaymentAttemptAuthorizationFailed = "payment_attempt.authorization_failed";

	public const string PaymentAttemptAuthorized = "payment_attempt.authorized";

	public const string PaymentAttemptCancelled = "payment_attempt.cancelled";

	public const string PaymentAttemptCaptureFailed = "payment_attempt.capture_failed";

	public const string PaymentAttemptCaptureRequested = "payment_attempt.capture_requested";

	public const string PaymentAttemptExpired = "payment_attempt.expired";

	public const string PaymentAttemptFailedToProcess = "payment_attempt.failed_to_process";

	public const string PaymentAttemptPaid = "payment_attempt.paid";

	public const string PaymentAttemptPendingAuthorization = "payment_attempt.pending_authorization";

	public const string PaymentAttemptReceived = "payment_attempt.received";

	public const string PaymentAttemptRiskDeclined = "payment_attempt.risk_declined";

	public const string PaymentAttemptSettled = "payment_attempt.settled";

	public const string PaymentConsentCreated = "payment_consent.created";

	public const string PaymentConsentDisabled = "payment_consent.disabled";

	public const string PaymentConsentPaused = "payment_consent.paused";

	public const string PaymentConsentPending = "payment_consent.pending";

	public const string PaymentConsentRequiresCustomerAction = "payment_consent.requires_customer_action";

	public const string PaymentConsentRequiresPaymentMethod = "payment_consent.requires_payment_method";

	public const string PaymentConsentUpdated = "payment_consent.updated";

	public const string PaymentConsentVerificationFailed = "payment_consent.verification_failed";

	public const string PaymentConsentVerified = "payment_consent.verified";

	public const string PaymentDisputeAccepted = "payment_dispute.accepted";

	public const string PaymentDisputeChallenged = "payment_dispute.challenged";

	public const string PaymentDisputeExpired = "payment_dispute.expired";

	public const string PaymentDisputeLost = "payment_dispute.lost";

	public const string PaymentDisputePendingClosure = "payment_dispute.pending_closure";

	public const string PaymentDisputePendingDecision = "payment_dispute.pending_decision";

	public const string PaymentDisputeRequiresResponse = "payment_dispute.requires_response";

	public const string PaymentDisputeReversed = "payment_dispute.reversed";

	public const string PaymentDisputeWon = "payment_dispute.won";

	public const string PaymentIntentCancelled = "payment_intent.cancelled";

	public const string PaymentIntentCreated = "payment_intent.created";

	public const string PaymentIntentPaymentFailed = "payment_intent.payment_failed";

	public const string PaymentIntentPending = "payment_intent.pending";

	public const string PaymentIntentPendingReview = "payment_intent.pending_review";

	public const string PaymentIntentRequiresCapture = "payment_intent.requires_capture";

	public const string PaymentIntentRequiresCustomerAction = "payment_intent.requires_customer_action";

	public const string PaymentIntentRequiresPaymentMethod = "payment_intent.requires_payment_method";

	public const string PaymentIntentSucceeded = "payment_intent.succeeded";

	public const string PaymentIntentUpdated = "payment_intent.updated";

	public const string PaymentLinkCreated = "payment_link.created";

	public const string PaymentLinkPaid = "payment_link.paid";

	public const string PaymentMethodAttached = "payment_method.attached";

	public const string PaymentMethodCreated = "payment_method.created";

	public const string PaymentMethodDetached = "payment_method.detached";

	public const string PaymentMethodDisabled = "payment_method.disabled";

	public const string PaymentMethodUpdated = "payment_method.updated";

	public const string PayoutBatchTransfersApprovalBlocked = "payout.batch_transfers.approval_blocked";

	public const string PayoutBatchTransfersApprovalRecalled = "payout.batch_transfers.approval_recalled";

	public const string PayoutBatchTransfersApprovalRejected = "payout.batch_transfers.approval_rejected";

	public const string PayoutBatchTransfersBooked = "payout.batch_transfers.booked";

	public const string PayoutBatchTransfersBooking = "payout.batch_transfers.booking";

	public const string PayoutBatchTransfersCancellationRequested = "payout.batch_transfers.cancellation_requested";

	public const string PayoutBatchTransfersCancelled = "payout.batch_transfers.cancelled";

	public const string PayoutBatchTransfersDrafting = "payout.batch_transfers.drafting";

	public const string PayoutBatchTransfersFailed = "payout.batch_transfers.failed";

	public const string PayoutBatchTransfersFundingCancelled = "payout.batch_transfers.funding.cancelled";

	public const string PayoutBatchTransfersFundingFailed = "payout.batch_transfers.funding.failed";

	public const string PayoutBatchTransfersFundingFunded = "payout.batch_transfers.funding.funded";

	public const string PayoutBatchTransfersFundingProcessing = "payout.batch_transfers.funding.processing";

	public const string PayoutBatchTransfersFundingRequiresFundingConfirmation = "payout.batch_transfers.funding.requires_funding_confirmation";

	public const string PayoutBatchTransfersFundingReversed = "payout.batch_transfers.funding.reversed";

	public const string PayoutBatchTransfersFundingScheduled = "payout.batch_transfers.funding.scheduled";

	public const string PayoutBatchTransfersInApproval = "payout.batch_transfers.in_approval";

	public const string PayoutBatchTransfersOverdue = "payout.batch_transfers.overdue";

	public const string PayoutBatchTransfersPartiallyBooked = "payout.batch_transfers.partially_booked";

	public const string PayoutBatchTransfersScheduled = "payout.batch_transfers.scheduled";

	public const string PayoutTransferApprovalBlocked = "payout.transfer.approval_blocked";

	public const string PayoutTransferApprovalRecalled = "payout.transfer.approval_recalled";

	public const string PayoutTransferApprovalRejected = "payout.transfer.approval_rejected";

	public const string PayoutTransferCancellationRequested = "payout.transfer.cancellation_requested";

	public const string PayoutTransferCancelled = "payout.transfer.cancelled";

	public const string PayoutTransferFailed = "payout.transfer.failed";

	public const string PayoutTransferFundingCancelled = "payout.transfer.funding.cancelled";

	public const string PayoutTransferFundingFailed = "payout.transfer.funding.failed";

	public const string PayoutTransferFundingFunded = "payout.transfer.funding.funded";

	public const string PayoutTransferFundingProcessing = "payout.transfer.funding.processing";

	public const string PayoutTransferFundingRequiresFundingConfirmation = "payout.transfer.funding.requires_funding_confirmation";

	public const string PayoutTransferFundingReversed = "payout.transfer.funding.reversed";

	public const string PayoutTransferFundingScheduled = "payout.transfer.funding.scheduled";

	public const string PayoutTransferInApproval = "payout.transfer.in_approval";

	public const string PayoutTransferOverdue = "payout.transfer.overdue";

	public const string PayoutTransferPaid = "payout.transfer.paid";

	public const string PayoutTransferProcessing = "payout.transfer.processing";

	public const string PayoutTransferScheduled = "payout.transfer.scheduled";

	public const string PayoutTransferSent = "payout.transfer.sent";

	public const string PlatformLiquidityProgramLowBalance = "platform_liquidity_program.low_balance";

	public const string PlatformReportCompleted = "platform_report.completed";

	public const string PlatformReportFailed = "platform_report.failed";

	public const string PosTerminalActivated = "pos.terminal.activated";

	public const string PosTerminalAdminPasswordStatusActivated = "pos.terminal.admin_password_status.activated";

	public const string PosTerminalAdminPasswordStatusLocked = "pos.terminal.admin_password_status.locked";

	public const string PosTerminalAdminPasswordStatusResetRequested = "pos.terminal.admin_password_status.reset_requested";

	public const string PosTerminalDeactivated = "pos.terminal.deactivated";

	public const string PosTerminalRefundPasswordStatusActivated = "pos.terminal.refund_password_status.activated";

	public const string PosTerminalRefundPasswordStatusLocked = "pos.terminal.refund_password_status.locked";

	public const string PosTerminalRefundPasswordStatusOptedOut = "pos.terminal.refund_password_status.opted_out";

	public const string PosTerminalRefundPasswordStatusResetRequested = "pos.terminal.refund_password_status.reset_requested";

	public const string PosTerminalTerminated = "pos.terminal.terminated";

	public const string PosTerminalUpdated = "pos.terminal.updated";

	public const string PspSettlementDepositActionRequired = "psp_settlement_deposit.action_required";

	public const string PspSettlementDepositMatched = "psp_settlement_deposit.matched";

	public const string PspSettlementDepositNew = "psp_settlement_deposit.new";

	public const string PspSettlementDepositSettled = "psp_settlement_deposit.settled";

	public const string PspSettlementIntentActionRequired = "psp_settlement_intent.action_required";

	public const string PspSettlementIntentCancelled = "psp_settlement_intent.cancelled";

	public const string PspSettlementIntentMatched = "psp_settlement_intent.matched";

	public const string PspSettlementIntentNew = "psp_settlement_intent.new";

	public const string PspSettlementIntentSettled = "psp_settlement_intent.settled";

	public const string PspSettlementIntentSubmitted = "psp_settlement_intent.submitted";

	public const string PspSettlementSplitCancelled = "psp_settlement_split.cancelled";

	public const string PspSettlementSplitCreateFailed = "psp_settlement_split.create_failed";

	public const string PspSettlementSplitFailed = "psp_settlement_split.failed";

	public const string PspSettlementSplitMatched = "psp_settlement_split.matched";

	public const string PspSettlementSplitNew = "psp_settlement_split.new";

	public const string PspSettlementSplitPending = "psp_settlement_split.pending";

	public const string PspSettlementSplitSettled = "psp_settlement_split.settled";

	public const string RefundAccepted = "refund.accepted";

	public const string RefundFailed = "refund.failed";

	public const string RefundReceived = "refund.received";

	public const string RefundSettled = "refund.settled";

	public const string ReservePlanRequiresAction = "reserve_plan.requires_action";

	public const string ReservePlanUpdated = "reserve_plan.updated";

	public const string RfiActionRequired = "rfi.action_required";

	public const string RfiAnswered = "rfi.answered";

	public const string RfiClosed = "rfi.closed";

	public const string RiskRiskReportsCompleted = "risk.risk_reports.completed";

	public const string RiskRiskReportsFailed = "risk.risk_reports.failed";

	public const string SellerActive = "seller.active";

	public const string SellerInReview = "seller.in_review";

	public const string SellerInactive = "seller.inactive";

	public const string SellerPendingDeactivation = "seller.pending_deactivation";

	public const string SellerRejected = "seller.rejected";

	public const string SellerSuspended = "seller.suspended";

	public const string SpendBillAwaitingApproval = "spend.bill.awaiting_approval";

	public const string SpendBillAwaitingPayment = "spend.bill.awaiting_payment";

	public const string SpendBillDeleted = "spend.bill.deleted";

	public const string SpendBillPaid = "spend.bill.paid";

	public const string SpendBillPaymentInProgress = "spend.bill.payment_in_progress";

	public const string SpendBillRejected = "spend.bill.rejected";

	public const string SpendBillScheduled = "spend.bill.scheduled";

	public const string SpendBillUpdated = "spend.bill.updated";

	public const string SpendExpenseApproved = "spend.expense.approved";

	public const string SpendExpenseArchived = "spend.expense.archived";

	public const string SpendExpenseAwaitingApproval = "spend.expense.awaiting_approval";

	public const string SpendExpenseDeleted = "spend.expense.deleted";

	public const string SpendExpenseDraft = "spend.expense.draft";

	public const string SpendExpenseRejected = "spend.expense.rejected";

	public const string SpendExpenseUpdated = "spend.expense.updated";

	public const string SpendReimbursementReportAwaitingApproval = "spend.reimbursement_report.awaiting_approval";

	public const string SpendReimbursementReportAwaitingPayment = "spend.reimbursement_report.awaiting_payment";

	public const string SpendReimbursementReportDeleted = "spend.reimbursement_report.deleted";

	public const string SpendReimbursementReportDraft = "spend.reimbursement_report.draft";

	public const string SpendReimbursementReportMarkAsPaid = "spend.reimbursement_report.mark_as_paid";

	public const string SpendReimbursementReportPaid = "spend.reimbursement_report.paid";

	public const string SpendReimbursementReportPaymentInProgress = "spend.reimbursement_report.payment_in_progress";

	public const string SpendReimbursementReportRejected = "spend.reimbursement_report.rejected";

	public const string SpendReimbursementReportUpdated = "spend.reimbursement_report.updated";

	public const string SubscriptionActive = "subscription.active";

	public const string SubscriptionCancelled = "subscription.cancelled";

	public const string SubscriptionCreated = "subscription.created";

	public const string SubscriptionInTrial = "subscription.in_trial";

	public const string SubscriptionModified = "subscription.modified";

	public const string SubscriptionUnpaid = "subscription.unpaid";

	public const string UsageEventAggregationFailed = "usage_event.aggregation_failed";
}
