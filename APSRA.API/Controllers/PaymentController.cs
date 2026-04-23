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
    public class PaymentController : BaseApiController
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet("booking/{bookingId}")]
        public async Task<IActionResult> GetPayments(Guid bookingId)
        {
            var payments = await _paymentService.GetPaymentsByBookingIdAsync(bookingId, UserCompanyId);
            return SuccessResponse(payments);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(Payment payment)
        {
            payment.CompanyId = UserCompanyId;
            var id = await _paymentService.CreatePaymentAsync(payment);
            return CreatedResponse(id);
        }

        [HttpGet("booking/{bookingId}/total")]
        public async Task<IActionResult> GetTotalPaid(Guid bookingId)
        {
            var total = await _paymentService.GetTotalPaidForBookingAsync(bookingId, UserCompanyId);
            return SuccessResponse(new { total });
        }
    }
}
