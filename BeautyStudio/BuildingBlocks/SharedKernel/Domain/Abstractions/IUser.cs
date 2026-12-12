namespace SharedKernel.Domain.Abstractions
{
    public interface IUser
    {
        int UserId { get; }
        string Token { get; }
    }
}
