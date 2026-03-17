using DomainDrivenDesignExample.API.SharedKernels;

namespace DomainDrivenDesignExample.API.Infrastructure.Identities
{
    public static class IdentityExtensions
    {
        public static IServiceCollection AddIdentity(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IUserContext, UserContext>();


            return services;
        }
    }
}
