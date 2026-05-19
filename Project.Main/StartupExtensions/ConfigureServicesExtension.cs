using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Main.Filters.ActionFilters;
using Repositories;
using RepositoryContracts;
using ServiceContracts;
using Services;

namespace Project.Main.StartupExtensions;

public static class ConfigureServicesExtension
{
    public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenApi();
        services.AddControllersWithViews(options =>
        {
            options.Filters.Add(new TypeFilterAttribute(typeof(ResponseHeaderActionFilter))
            {
                Arguments = ["X-Global-Key", "Global-Value", 0]
            });
        });

        services.AddHttpLogging(options => { });

        services.AddScoped<ICountriesRepository, CountriesRepository>();
        services.AddScoped<IPersonsRepository, PersonsRepository>();

        services.AddScoped<ICountriesService, CountriesService>();
        services.AddScoped<IPersonsService, PersonsService>();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });
    }
}