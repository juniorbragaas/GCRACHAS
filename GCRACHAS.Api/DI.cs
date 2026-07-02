using GCRACHAS.BO;
using GCRACHAS.BO.Interfaces;
using GCRACHAS.Repository;
using GCRACHAS.Repository.Interfaces;

namespace GCRACHAS.Api
{
    public static class DI
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
        {
            //Injecao de Dependencias


            //REPOSITORY
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();

            //BO
            services.AddScoped<IUsuarioBO, UsuarioBO>();

            return services;

        }
    }
}
