using APSRA.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APSRA.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<Payment>> GetPaymentsByBookingIdAsync(Guid bookingId, Guid companyId);
        Task<Guid> CreatePaymentAsync(Payment payment);
        Task<decimal> GetTotalPaidForBookingAsync(Guid bookingId, Guid companyId);
    }
}
