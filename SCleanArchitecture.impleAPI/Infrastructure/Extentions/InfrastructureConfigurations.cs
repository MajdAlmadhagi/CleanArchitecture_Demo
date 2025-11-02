using SCleanArchitecture.SimpleAPI.Infrastructure.Repositories;

namespace SCleanArchitecture.SimpleAPI.Infrastructure.Extentions;

public static class InfrastructureConfigurations

    //Repositoriesملف تجميع ال
    /*
     * هذا فقط ينظّم الكود.
بدلاً من تسجيل كل 
     * Repository 
     * يدويًا،
نضعها كلها في مكان واحد لتُسجَّل بسطر واحد لاحقًا.
     * 
     * 
     * 
     * 
     * 
     * 
     */
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddUserRepsitory();

        return services;
    }
}