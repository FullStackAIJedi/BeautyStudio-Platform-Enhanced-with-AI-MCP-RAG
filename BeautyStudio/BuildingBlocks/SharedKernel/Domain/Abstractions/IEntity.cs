namespace SharedKernel.Domain.Abstractions
{
    public interface IEntity
    {
        IReadOnlyCollection<IDomainEvent> Events { get; }
        void ClearEvents();
    }
}
