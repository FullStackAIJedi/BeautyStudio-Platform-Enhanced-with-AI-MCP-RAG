namespace Salon.Domain.Exceptions
{
    using SharedKernel.Exceptions;

    public class InvalidEmployeeServiceException 
        : BaseDomainException
    {
        public InvalidEmployeeServiceException()
        { }

        public InvalidEmployeeServiceException(string error)
            => this.Error = error;
    }
}