using APSRA.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APSRA.Application.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetBookingsAsync(Guid companyId);
        Task<Booking> GetBookingByIdAsync(Guid id, Guid companyId);
        Task<Guid> CreateBookingAsync(Booking booking);
        Task UpdateBookingAsync(Booking booking);
        Task<bool> CheckAvailabilityAsync(Guid itemId, DateTime date, int requestedQuantity, Guid companyId, Guid? excludeBookingId = null);
    }
}
