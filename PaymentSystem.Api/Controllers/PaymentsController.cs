using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using PaymentSystem.Application.Payments.Commands.CreatePayment;

namespace PaymentSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class PaymentsController(IMediator mediator) : ControllerBase
    {
        private IMediator _mediator { get; } = mediator;

        [Idempotent]
        [HttpPost]
        public async Task<IActionResult> CreatePaymentAsync(CreatePaymentCommand request)
            => Created(HttpContext.Request.GetDisplayUrl(), await _mediator.Send(request));
    }
}
