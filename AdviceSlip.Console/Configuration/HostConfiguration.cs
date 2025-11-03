using AdviceSlip.Lib.Configuration;
using Microsoft.Extensions.Hosting;

namespace AdviceSlip.Api.Configuration;

public static class HostConfiguration
{
    public static IHost Build(string[]? args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddLibServices();
            })
            .Build();
    }
}