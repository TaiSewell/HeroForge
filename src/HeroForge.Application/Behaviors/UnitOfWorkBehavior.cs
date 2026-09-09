using HeroForge.Application.Common;
using MediatR;

namespace HeroForge.Application.Behaviors;

public class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublisher _publisher;

    public UnitOfWorkBehavior(IUnitOfWork unitOfWork, IPublisher publisher)
    {
        _unitOfWork = unitOfWork;
        _publisher = publisher;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var response = await next();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var domainEvent in _unitOfWork.CollectPendingDomainEvents())
        {
            // Cast to object: MediatR's generic Publish<T> binds handlers using the
            // compile-time type, which here would be the IDomainEvent interface, not
            // the concrete event. The object overload resolves handlers from the
            // runtime type instead, so CharacterCreatedEvent actually reaches
            // INotificationHandler<CharacterCreatedEvent>.
            await _publisher.Publish((object)domainEvent, cancellationToken);
        }

        return response;
    }
}
