using APSRA.Application.Interfaces;
using APSRA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APSRA.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IApplicationDbContext _context;

        public PaymentService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByBookingIdAsync(Guid bookingId, Guid companyId)
        {
            return await _context.Payments
                .Where(p => p.BookingId == bookingId && p.CompanyId == companyId && !p.IsDeleted)
                .OrderBy(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Guid> CreatePaymentAsync(Payment payment)
        {
            payment.Id = Guid.NewGuid();
            _context.Payments.Add(payment);
            
            // Also update the Booking's AdvancePaid if this is an advance payment
            if (payment.Stage == PaymentStage.Advance)
            {
                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == payment.BookingId);
                if (booking != null)
                {
                    booking.AdvancePaid += payment.Amount;
                }
            }

            await _context.SaveChangesAsync();
            return payment.Id;
        }

        public async Task<decimal> GetTotalPaidForBookingAsync(Guid bookingId, Guid companyId)
        {
            return await _context.Payments
                .Where(p => p.BookingId == bookingId && p.CompanyId == companyId && !p.IsDeleted)
                .SumAsync(p => p.Amount);
        }
    }
}
