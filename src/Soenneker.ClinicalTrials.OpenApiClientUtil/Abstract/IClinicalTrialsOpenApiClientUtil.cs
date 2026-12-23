using Soenneker.ClinicalTrials.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.ClinicalTrials.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IClinicalTrialsOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the typed client.</summary>
    ValueTask<ClinicalTrialsOpenApiClient> Get(CancellationToken cancellationToken = default);
}

