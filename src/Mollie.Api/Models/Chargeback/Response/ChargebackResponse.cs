using System;
using System.Text.Json.Serialization;

namespace Mollie.Api.Models.Chargeback.Response {
    public record ChargebackResponse : IEntity {
        /// <summary>
        /// Indicates the response contains a chargeback object. Will always contain the string chargeback for this endpoint.
        /// </summary>
        public required string Resource { get; set; }

		/// <summary>
		/// The chargeback's unique identifier, for example chb_n9z0tp.
		/// </summary>
		public required string Id { get; set; }

        /// <summary>
        /// Whether this entity was created in live mode or in test mode.
        /// </summary>
        public required Mode Mode { get; set; }

        /// <summary>
        /// The amount charged back.
        /// </summary>
        public required Amount Amount { get; set; }

        /// <summary>
        /// This optional field will contain the amount that will be deducted from your account, converted to the currency
        /// your account is settled in. It follows the same syntax as the amount property.
        /// </summary>
        public Amount? SettlementAmount { get; set; }

        /// <summary>
        /// The identifier referring to the settlement this chargeback was settled with. For example, stl_BkEjN2eBb.
        /// This field is omitted if the chargeback is not settled (yet).
        /// </summary>
        public string? SettlementId { get; set; }

        /// <summary>
        /// The date and time the chargeback was issued, in ISO 8601 format.
        /// </summary>
        public required DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// The date and time the chargeback was reversed, in ISO 8601 format.
        /// </summary>
        public DateTimeOffset? ReversedAt { get; set; }

        /// <summary>
        /// The id of the payment this chargeback belongs to.
        /// </summary>
		public required string PaymentId { get; set; }

		/// <summary>
        /// The reason given for a Chargeback, this can help determine the cost for the chargeback
        /// </summary>
        public ChargebackResponseReason? Reason { get; set; }

        /// <summary>
        /// An object with the embedded resources that were requested.
        /// </summary>
        [JsonPropertyName("_embedded")]
        public ChargebackEmbeddedResponse? Embedded { get; set; }

        /// <summary>
        /// An object with several URL objects relevant to the chargeback. Every URL object will contain an href and a type field.
        /// </summary>
        [JsonPropertyName("_links")]
        public required ChargebackResponseLinks Links { get; set; }
    }
}
