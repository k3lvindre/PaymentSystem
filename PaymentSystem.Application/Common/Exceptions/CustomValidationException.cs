using PaymentSystem.Application.Common.Models;

namespace PaymentSystem.Application.Common.Exceptions
{
    [Serializable]
    public class CustomValidationException : BaseException
    {
        public CustomValidationException()
        {
        }

        public CustomValidationException(ErrorResponseDto errorResponseDto) : base(errorResponseDto)
        {
        }

    }
}
