using DomainDrivenDesignExample.API.BoundedContexts.Ticketing;

namespace DomainDrivenDesignExample.API.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public Task<int> CommitAsync()
        {
            return context.SaveChangesAsync();
        }
    }
}
