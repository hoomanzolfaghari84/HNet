using HNet.Domain.Contracts;
using HNet.Social.Application.Abstractions;
using HNet.Social.Infrastructure.Events;
using HNet.Social.Infrastructure.Persistence;
using HNet.Social.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HNet.Social.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(o =>
                o.UseSqlServer(connectionString));

            services.AddScoped<IProfileRepository, ProfileRepository>();
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEventDispatcher, InMemoryEventDispatcher>();

            return services;
        }
    }
}
