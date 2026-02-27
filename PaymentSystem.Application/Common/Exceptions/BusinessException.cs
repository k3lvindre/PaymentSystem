using PaymentSystem.Application.Common.Models;

namespace PaymentSystem.Application.Common.Exceptions
{
	[Serializable]
    public class BusinessException : BaseException
    {
        public BusinessException()
        {
        }

        public BusinessException(ErrorResponseDto errorResponseDto) : base(errorResponseDto)
        {
        }

	}
}
