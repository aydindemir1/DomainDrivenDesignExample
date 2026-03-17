using DomainDrivenDesignExample.API.SharedKernels.Repositories;

namespace DomainDrivenDesignExample.API.BoundedContexts.Catalog.Repositories
{
    public interface ICinemaRepository : IGenericRepository<Cinema>
    {
        Task<Cinema?> GetByHallId(Guid hallId);
    }
}
