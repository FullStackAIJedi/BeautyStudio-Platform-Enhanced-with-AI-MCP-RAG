namespace Salon.Domain.Exceptions
{
    using SharedKernel.Exceptions;

    public class InvalidLocationServiceException 
        : BaseDomainException
    {
        public InvalidLocationServiceException()
        { }

        public InvalidLocationServiceException(string error)
            => this.Error = error;
    }
}