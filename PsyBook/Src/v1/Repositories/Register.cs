using PsyBook.Src.v1.Services;

namespace PsyBook.Src.v1.Repositories;

public static class Register
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<SessionRepository>();
        services.AddScoped<PatientRepository>();
        services.AddScoped<UserRepository>();

        return services;
    }
}
