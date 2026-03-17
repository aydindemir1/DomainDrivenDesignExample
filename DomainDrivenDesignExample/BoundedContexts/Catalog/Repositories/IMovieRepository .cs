using DomainDrivenDesignExample.API.SharedKernels.Repositories;

namespace DomainDrivenDesignExample.API.BoundedContexts.Catalog.Repositories
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<bool> CheckIfMovieExists(string title);
    }
}
