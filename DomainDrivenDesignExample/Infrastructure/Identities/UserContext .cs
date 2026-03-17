using DomainDrivenDesignExample.API.SharedKernels;

namespace DomainDrivenDesignExample.API.Infrastructure.Identities
{
    public class UserContext : IUserContext
    {
        public Guid UserId => Guid.Parse("019CE790-2DB9-7CBC-B9BB-9B5558861D9F");
        public string UserName => "ahmet16";
        public string Email => "ahmet16@outlook.com";
    }
}
