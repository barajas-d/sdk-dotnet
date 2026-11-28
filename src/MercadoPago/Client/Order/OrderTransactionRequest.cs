// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Client.Order
{
    using System.Collections.Generic;

    /// <summary>
    /// Request payload for adding a transaction to an existing order via
    /// <c>POST /v1/orders/{id}/transactions</c>. A transaction groups one or more
    /// individual payments that together fulfil the order amount.
    /// </summary>
    /// <seealso cref="OrderCreateRequest"/>
    /// <seealso cref="OrderTransactionClient.Create(string, OrderTransactionRequest, RequestOptions)"/>
    /// <seealso cref="OrderPaymentRequest"/>
    public class OrderTransactionRequest : IdempotentRequest
    {
        /// <summary>
        /// List of payments that compose this transaction. Each payment specifies an amount,
        /// payment method, and optional recurring-payment configuration.
        /// </summary>
        /// <seealso cref="OrderPaymentRequest"/>
        public IList<OrderPaymentRequest> Payments { get; set; }

        /// <summary>
        /// Cash-out transactions included when creating a QR cash-out order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("cash_outs")]
        public IList<OrderCashOutRequest> CashOuts { get; set; }
    }

    /// <summary>
    /// Cash-out transaction supplied when creating a QR cash-out order.
    /// </summary>
    public class OrderCashOutRequest
    {
        /// <summary>
        /// Cash-out amount expressed as a decimal string.
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// Additional cash-out information.
        /// </summary>
        public OrderCashOutAdditionalInfoRequest AdditionalInfo { get; set; }
    }

    /// <summary>
    /// Additional details for a QR cash-out transaction.
    /// </summary>
    public class OrderCashOutAdditionalInfoRequest
    {
        public string AgencyType { get; set; }

        public string BankServiceCode { get; set; }

        public long? ExternalCashierId { get; set; }

        public bool? FixedAmount { get; set; }
    }

}
