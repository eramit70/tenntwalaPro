using APSRA.Domain.Common;
using System;
using System.Collections.Generic;

namespace APSRA.Domain.Entities
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled
    }

    public class Booking : BaseEntity
    {
        public string CustomerName { get; set; }
        public string Mobile { get; set; }
        public string? Village { get; set; }
        public string? Address { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AdvancePaid { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public bool HasConflict { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
        public ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
