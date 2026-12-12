namespace Salon.Application.Common
{
    using SharedKernel.Domain.Abstractions;

    public interface IEventHandler<in TEvent>
        where TEvent : IDomainEvent
    {
        Task Handle(TEvent domainEvent);
    }
}
