
using Microsoft.EntityFrameworkCore;
using SurveyBasket.Api.Persistence;
using System.Reflection;

namespace SurveyBasket.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDependencies(this IServiceCollection services,IConfiguration configuration) 
        {
           services.AddControllers();//.AddFluentValidation();
                                     // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                throw new InvalidOperationException("connection string 'DefaultConnection' not found.");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            services.AddOpenApi();

            //services.AddSingleton<IMapper>(new Mapper(mappingConfig));
            services.AddScoped<IPollService, PollService>();

         
            return services;
        }

        public static IServiceCollection AddMapsterConf(this IServiceCollection services)
        {
            // add mapster configuration ---------------------
            var mappingConfig = TypeAdapterConfig.GlobalSettings;
            mappingConfig.Scan(Assembly.GetExecutingAssembly());
            // ---------------------------

            return services;
        }


        public static IServiceCollection AddFluentValidationConf(this IServiceCollection services)
        {
            // validation---------------------
            services
                 .AddFluentValidationAutoValidation()
                 .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            // ---------------------------
            return services;
        }
    }
}
