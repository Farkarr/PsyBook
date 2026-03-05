namespace PsyBook.Src.v1.Services;

public static class Register
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<PatientService>();
        services.AddScoped<UserService>();
        services.AddScoped<SessionService>();

        return services;
    }
}
