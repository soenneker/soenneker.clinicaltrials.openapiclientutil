using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.ClinicalTrials.HttpClients.Registrars;
using Soenneker.ClinicalTrials.OpenApiClientUtil.Abstract;

namespace Soenneker.ClinicalTrials.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class ClinicalTrialsOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="ClinicalTrialsOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddClinicalTrialsOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddClinicalTrialsOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IClinicalTrialsOpenApiClientUtil, ClinicalTrialsOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="ClinicalTrialsOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddClinicalTrialsOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddClinicalTrialsOpenApiHttpClientAsSingleton()
                .TryAddScoped<IClinicalTrialsOpenApiClientUtil, ClinicalTrialsOpenApiClientUtil>();

        return services;
    }
}
