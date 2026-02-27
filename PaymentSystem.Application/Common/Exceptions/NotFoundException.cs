using PaymentSystem.Application.Common.Models;

namespace PaymentSystem.Application.Common.Exceptions
{
	[Serializable]
	public class NotFoundException : BaseException
    {
        public NotFoundException()
        {
        }

        public NotFoundException(ErrorResponseDto errorResponseDto) : base(errorResponseDto)
        {
        }

	}
}
