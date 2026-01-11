using Yarp.ReverseProxy.Transforms;

namespace VHub.ApiGateway.WebApi;

public static class Registrar
{
    public static IServiceCollection AddServices(this IServiceCollection services, 
        IConfiguration config)
    {
        services.AddHealthChecks();
        services.AddYarp(config);
        services.AddLogger();

        return services;
    }

    private static IServiceCollection AddYarp(this IServiceCollection services, 
        IConfiguration config) 
    {
        services.AddReverseProxy()
            .LoadFromConfig(config.GetSection("ReverseProxy"));
        return services;
    }

    private static IServiceCollection AddLogger(this IServiceCollection services)
    {
        services.AddHttpLogging(options =>
        {
            options.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
        });
        return services;
    }
}
