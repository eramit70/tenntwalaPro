using APSRA.Domain.Common;
using System;

namespace APSRA.Domain.Entities
{
    public class BookingItem : BaseEntity
    {
        public Guid BookingId { get; set; }
        public Booking Booking { get; set; }
        public Guid ItemId { get; set; }
        public InventoryItem Item { get; set; }
        public int Quantity { get; set; }
        public decimal RateAtBooking { get; set; }
    }
}
