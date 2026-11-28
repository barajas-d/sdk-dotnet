namespace MercadoPago.Client.Order
{
    /// <summary>
    /// Request to simulate the final status of a Point order created with test credentials.
    /// </summary>
    public class OrderEventRequest
    {
        /// <summary>
        /// Final status to simulate for the order.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Number of installments, when the payment method is a credit card.
        /// </summary>
        public int? Installments { get; set; }

        /// <summary>
        /// Card brand or payment method to simulate for a processed or failed order.
        /// </summary>
        public string PaymentMethodId { get; set; }

        /// <summary>
        /// Type of payment method used in the transaction.
        /// </summary>
        public string PaymentMethodType { get; set; }

        /// <summary>
        /// Payment status detail for a processed or failed order.
        /// </summary>
        public string StatusDetail { get; set; }
    }
}
