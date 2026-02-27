using PaymentSystem.Application.Common.Models;

namespace PaymentSystem.Application.Common.Exceptions
{
	[Serializable]
	public class UnauthorizedException : BaseException
    {
        public UnauthorizedException()
        {
        }

        public UnauthorizedException(ErrorResponseDto errorResponseDto) : base(errorResponseDto)
        {
        }

	}
}
