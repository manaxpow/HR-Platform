using System;

public static class DependencyInjetion
{
    public static IServiceCollection AddDependencyInjetion(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
