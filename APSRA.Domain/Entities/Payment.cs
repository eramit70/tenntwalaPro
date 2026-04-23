using APSRA.Domain.Common;
using System;

namespace APSRA.Domain.Entities
{
    public enum PaymentStage
    {
        Advance,
        Loading,
        Final
    }

    public class Payment : BaseEntity
    {
        public Guid BookingId { get; set; }
        public Booking Booking { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; } // Cash, Online, etc.
        public PaymentStage Stage { get; set; }
        public string? TransactionId { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
