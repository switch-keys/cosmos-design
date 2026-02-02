using Ardalis.GuardClauses;
using Ardalis.SharedKernel;
using hd.server.Core.Services;
using hd.server.Core.Services.Interfaces;
using hd.server.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace hd.server.Infrastructure;
public static class InfrastructureServiceExtensions
{
  public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        ConfigurationManager config,
        ILogger logger)
  {
        string connectionString = config.GetConnectionString("SqliteConnection");
        services.AddDbContext<AppDbContext>(options =>
         options.UseSqlite(connectionString));

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
        services.AddScoped<ISpaceTimeService, SpaceTimeService>();
        services.AddScoped<IHumanService, HumanService>();

        logger.LogInformation("{Project} services registered", "Infrastructure");

        return services;
  }
}
