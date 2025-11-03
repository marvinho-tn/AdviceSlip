using AdviceSlip.Api.Services;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace AdviceSlip.Api.Configuration;

public static class IoCSettings
{
    public static void AddApiServices(this IServiceCollection services)
    {   
        services.AddRefitClient<IAdviceSlipExternalService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.adviceslip.com"));

        services.AddScoped<IAdviceSlipService, AdviceSlipService>();
    }
}