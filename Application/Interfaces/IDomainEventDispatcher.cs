using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces;

public interface IDomainEventDispatcher
{
    Task DispatchEventsAsync(DbContext context);
}