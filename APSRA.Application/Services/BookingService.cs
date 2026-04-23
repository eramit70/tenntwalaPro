using APSRA.Application.Interfaces;
using APSRA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APSRA.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IApplicationDbContext _context;

        public BookingService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> GetBookingsAsync(Guid companyId)
        {
            return await _context.Bookings
                .Include(b => b.BookingItems)
                .ThenInclude(bi => bi.Item)
                .Where(b => b.CompanyId == companyId && !b.IsDeleted)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<Booking> GetBookingByIdAsync(Guid id, Guid companyId)
        {
            return await _context.Bookings
                .Include(b => b.BookingItems)
                .ThenInclude(bi => bi.Item)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.Id == id && b.CompanyId == companyId && !b.IsDeleted);
        }

        public async Task<Guid> CreateBookingAsync(Booking booking)
        {
            booking.Id = Guid.NewGuid();
            
            // Validate availability for each item and set conflict flag if necessary
            booking.HasConflict = false;
            foreach (var item in booking.BookingItems)
            {
                var isAvailable = await CheckAvailabilityAsync(item.ItemId, booking.BookingDate, item.Quantity, booking.CompanyId);
                if (!isAvailable)
                {
                    booking.HasConflict = true;
                }
                
                item.Id = Guid.NewGuid();
                item.BookingId = booking.Id;
            }

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking.Id;
        }

        public async Task UpdateBookingAsync(Booking booking)
        {
            // Re-check conflict flag on update
            booking.HasConflict = false;
            foreach (var item in booking.BookingItems)
            {
                var isAvailable = await CheckAvailabilityAsync(item.ItemId, booking.BookingDate, item.Quantity, booking.CompanyId, booking.Id);
                if (!isAvailable)
                {
                    booking.HasConflict = true;
                }
            }

            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CheckAvailabilityAsync(Guid itemId, DateTime date, int requestedQuantity, Guid companyId, Guid? excludeBookingId = null)
        {
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.CompanyId == companyId);
            
            if (item == null) return false;

            // Simple conflict detection: Sum quantities of this item in other bookings for the same date
            var usedQuantity = await _context.BookingItems
                .Where(bi => bi.ItemId == itemId && bi.Booking.BookingDate.Date == date.Date && !bi.Booking.IsDeleted && bi.Booking.Status != BookingStatus.Cancelled)
                .Where(bi => excludeBookingId == null || bi.BookingId != excludeBookingId)
                .SumAsync(bi => bi.Quantity);

            return (usedQuantity + requestedQuantity) <= item.TotalStock;
        }
    }
}
