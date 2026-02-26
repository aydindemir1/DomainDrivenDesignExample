namespace DomainDrivenDesignExample.API.BoundedContexts.Ticketing
{
    public interface IUnitOfWork
    {
        Task<int> CommitAsync();
    }
}
