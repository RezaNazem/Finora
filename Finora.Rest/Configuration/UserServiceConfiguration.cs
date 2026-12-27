using Finora.Application.ProjectName;
using Finora.Application.ProjectName.Ports.Driving;
using Finora.Application.ProjectName.Services;
using Finora.DB.ProjectName.Adapters;
using Finora.Domain.ProjectName.Ports.Driven.DB.Repo;
using Finora.Domain.ProjectName.Ports.Driven.DB.Utils;

namespace Finora.Rest.Configuration
{
    public static class UserServiceConfiguration
    {
        public static IServiceCollection AddApplicationsServices(this IServiceCollection services)
        {
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ICommonDataService, CommonDataService>();
            services.AddTransient<ICommonDataRepo, CommonDataRepo>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddTransient<GlobalExeptionHandlingMiddleware>();
            return services;
        }

    }

    
}
