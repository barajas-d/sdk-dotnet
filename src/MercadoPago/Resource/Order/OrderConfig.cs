// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Resource.Order
{
    /// <summary>
    /// Order-level configuration returned by the API, grouping payment method rules and online checkout behavior.
    /// </summary>
    /// <seealso cref="Order"/>
    public class OrderConfig
    {
        /// <summary>
        /// Text shown on the payer's credit card statement.
        /// </summary>
        public string StatementDescriptor { get; set; }

        /// <summary>
        /// Default offline payment expiration duration in ISO 8601 duration format.
        /// </summary>
        public string DefaultPaymentDueDate { get; set; }

        /// <summary>
        /// Configuration specific to the online checkout flow.
        /// </summary>
        /// <seealso cref="OrderOnlineConfig"/>
        public OrderOnlineConfig Online { get; set; }

        /// <summary>
        /// Payment method constraints configured for this order.
        /// </summary>
        /// <seealso cref="OrderPaymentMethodConfig"/>
        public OrderPaymentMethodConfig PaymentMethod { get; set; }

        /// <summary>
        /// QR Code configuration returned with a QR order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("qr")]
        public OrderQrConfig Qr { get; set; }
    }

    /// <summary>
    /// QR Code point-of-sale configuration returned by the Orders API.
    /// </summary>
    public class OrderQrConfig
    {
        /// <summary>
        /// External identifier of the point of sale.
        /// </summary>
        public string ExternalPosId { get; set; }

        /// <summary>
        /// QR Code mode associated with the order.
        /// </summary>
        public string Mode { get; set; }
    }
}
