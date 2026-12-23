using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.ClinicalTrials.HttpClients.Abstract;
using Soenneker.ClinicalTrials.OpenApiClientUtil.Abstract;
using Soenneker.ClinicalTrials.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.ClinicalTrials.OpenApiClientUtil;

public sealed class ClinicalTrialsOpenApiClientUtil : IClinicalTrialsOpenApiClientUtil
{
    private readonly AsyncSingleton<ClinicalTrialsOpenApiClient> _client;

    public ClinicalTrialsOpenApiClientUtil(IClinicalTrialsOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<ClinicalTrialsOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new ClinicalTrialsOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<ClinicalTrialsOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

