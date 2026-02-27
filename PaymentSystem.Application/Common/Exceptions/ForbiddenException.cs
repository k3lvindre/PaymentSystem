using PaymentSystem.Application.Common.Models;

namespace PaymentSystem.Application.Common.Exceptions
{
	[Serializable]
	public class ForbiddenException : BaseException
    {
        public ForbiddenException()
        {
        }

        public ForbiddenException(ErrorResponseDto errorResponseDto) : base(errorResponseDto)
        {
        }

	}
}
