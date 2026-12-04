namespace Salon.Domain.Exceptions
{ 

    using SharedKernel.Exceptions;

    public class InvalidVoteException : BaseDomainException
    {
        public InvalidVoteException() { }
        public InvalidVoteException(string error) => this.Error = error;
    }
}
