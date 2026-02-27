using PaymentSystem.Application.Common.Models;

namespace PaymentSystem.Application.Common.Exceptions
{
	[Serializable]
    public abstract class BaseException : Exception
    {
	    public ErrorResponseDto ErrorResponseDto { get; set; } = null!;

        protected BaseException() : base(string.Empty)
        {
        }

        protected BaseException(ErrorResponseDto errorResponseDto)
        {
            ErrorResponseDto = errorResponseDto;
        }

	}
}
