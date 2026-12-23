using Soenneker.ClinicalTrials.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.ClinicalTrials.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class ClinicalTrialsOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IClinicalTrialsOpenApiClientUtil _openapiclientutil;

    public ClinicalTrialsOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IClinicalTrialsOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var client = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}


