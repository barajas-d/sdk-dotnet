// API version: d0494f1c-8d81-4c76-ae1d-0c65bb8ef6de

namespace MercadoPago.Client.Order
{
    /// <summary>
    /// Top-level configuration for a payment order, grouping payment method restrictions
    /// and online checkout behavior settings.
    /// </summary>
    /// <seealso cref="OrderCreateRequest"/>
    /// <seealso cref="OrderPaymentMethodConfigRequest"/>
    /// <seealso cref="OrderOnlineConfigRequest"/>
    public class OrderConfigRequest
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
        /// Payment method restrictions and defaults, such as excluded methods, maximum
        /// installments, and the default payment method.
        /// </summary>
        public OrderPaymentMethodConfigRequest PaymentMethod { get; set; }

        /// <summary>
        /// Configuration specific to the online checkout flow, including redirect URLs,
        /// differential pricing, and 3-D Secure settings.
        /// </summary>
        public OrderOnlineConfigRequest Online { get; set; }

        /// <summary>
        /// QR Code configuration for order creation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("qr")]
        public OrderQrConfigRequest Qr { get; set; }
    }

    /// <summary>
    /// QR Code configuration supplied when creating an order.
    /// </summary>
    public class OrderQrConfigRequest
    {
        /// <summary>
        /// External identifier of the point of sale associated with the order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("external_pos_id")]
        public string ExternalPosId { get; set; }

        /// <summary>
        /// QR mode: static, dynamic, or hybrid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("mode")]
        public string Mode { get; set; }
    }
}
