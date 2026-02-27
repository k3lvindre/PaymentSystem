using MediatR;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using PaymentSystem.Application.Auth.CreateToken.Command.CreateToken;

namespace PaymentSystem.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        private IMediator _mediator { get; } = mediator;

        [Idempotent]
        [HttpPost("token")]
        public async Task<IActionResult> Token(CreateTokenCommand request)
            => Created(HttpContext.Request.GetDisplayUrl(), await _mediator.Send(request));
    }
}
