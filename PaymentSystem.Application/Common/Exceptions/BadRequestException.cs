using PaymentSystem.Application.Common.Models;

namespace PaymentSystem.Application.Common.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException()
        {
            
        }

        public BadRequestException(ErrorResponseDto errorResponseDto) : base(errorResponseDto)
        {
            
        }
    }
}
