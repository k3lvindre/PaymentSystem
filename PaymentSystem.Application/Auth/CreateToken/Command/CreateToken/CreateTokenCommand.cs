using MediatR;
using PaymentSystem.Application.Auth.DataTransferObjects;
using PaymentSystem.Application.Auth.Services;
using PaymentSystem.Application.Common.Exceptions;
using PaymentSystem.Application.Common.Models;
using PaymentSystem.Infrastructure.EntityFrameWork.DbContexts;

namespace PaymentSystem.Application.Auth.CreateToken.Command.CreateToken
{
    public record CreateTokenCommand(string ApiKey) : IRequest<CreateTokenResponseDto>;

    public class CreateTokenCommandHandler(
        IPaymentSystemDbContext paymentSystemDbContext,
        IAuthService authenticationService) : IRequestHandler<CreateTokenCommand, CreateTokenResponseDto>
    {
        private readonly IPaymentSystemDbContext _paymentSystemDbContext = paymentSystemDbContext;
        private readonly IAuthService _authenticationService = authenticationService;

        public async Task<CreateTokenResponseDto> Handle(CreateTokenCommand request, CancellationToken cancellationToken)
        {
            ValidateApiKey(request);

            var token = _authenticationService.GenerateToken();

            return await Task.FromResult(new CreateTokenResponseDto(token));
        }

        /// <summary>
        /// for simplicity i used hard coded api key but it can be stored in configuration or database
        /// </summary>
        /// <param name="request"></param>
        /// <exception cref="UnauthorizedException"></exception>
        private static void ValidateApiKey(CreateTokenCommand request)
        {
            if (request.ApiKey != "valid_api_key") 
                throw new UnauthorizedException(new ErrorResponseDto("Invalid Credentials!"));
        }
    }
}
