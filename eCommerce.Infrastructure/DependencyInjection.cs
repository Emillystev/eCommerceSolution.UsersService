using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.Db;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Extension method to add infrastructure services to the dependency injection container
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<UsersDbContext>(options => options.UseSqlServer(connectionString));
        return services.AddScoped<IUsersRepository, UsersRepository>();
    }
}
