using APSRA.Application.Interfaces;
using APSRA.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APSRA.API.Controllers
{
    [Authorize]
    public class BookingController : BaseApiController
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            var bookings = await _bookingService.GetBookingsAsync(UserCompanyId);
            return SuccessResponse(bookings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBooking(Guid id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id, UserCompanyId);
            if (booking == null) return NotFoundResponse();
            return SuccessResponse(booking);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(Booking booking)
        {
            booking.CompanyId = UserCompanyId;
            var id = await _bookingService.CreateBookingAsync(booking);
            return CreatedResponse(id);
        }

        [HttpGet("check-availability")]
        public async Task<IActionResult> CheckAvailability(Guid itemId, DateTime date, int quantity, Guid? excludeBookingId = null)
        {
            var isAvailable = await _bookingService.CheckAvailabilityAsync(itemId, date, quantity, UserCompanyId, excludeBookingId);
            return SuccessResponse(new { isAvailable }, isAvailable ? "Item is available" : "Warning: Requested quantity exceeds total stock for this date.");
        }
    }
}
