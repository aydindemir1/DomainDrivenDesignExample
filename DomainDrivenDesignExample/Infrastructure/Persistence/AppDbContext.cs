using DomainDrivenDesignExample.API.BoundedContexts.Catalog;
using DomainDrivenDesignExample.API.BoundedContexts.Scheduling;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.SeatHoldAggregate;
using DomainDrivenDesignExample.API.Infrastructure.MessageBroker;
using DomainDrivenDesignExample.API.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace DomainDrivenDesignExample.API.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        private readonly IDomainEventMediator? _domainEventMediator;
        private readonly IIntegrationEventBus? _integrationEventBus;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public AppDbContext(
            DbContextOptions<AppDbContext> options,
            IDomainEventMediator? domainEventMediator,
            IIntegrationEventBus? integrationEventBus)
            : base(options)
        {
            _domainEventMediator = domainEventMediator;
            _integrationEventBus = integrationEventBus;
        }

        public DbSet<TicketIssuance> TicketIssuances { get; set; } = null!;
        public DbSet<SeatHold> SeatHolds { get; set; } = null!;
        public DbSet<Schedule> Schedules { get; set; } = null!;
        public DbSet<Cinema> Cinemas { get; set; } = null!;
        public DbSet<Movie> Movies { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseLazyLoadingProxies();

            if (_integrationEventBus != null || _domainEventMediator != null)
            {
                optionsBuilder.AddInterceptors(
                    new DomainEventsInterceptor(_integrationEventBus, _domainEventMediator));
            }

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersistenceAssembly).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
