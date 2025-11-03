using AdviceSlip.Lib.Services;
using Microsoft.Extensions.DependencyInjection;
using Refit;

namespace AdviceSlip.Lib.Configuration;

public static class IoCExtensions
{
    public static void AddLibServices(this IServiceCollection services)
    {   
        services.AddRefitClient<IAdviceSlipExternalService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("https://api.adviceslip.com"));
        
        services.AddRefitClient<ILibreTranslateExternalService>()
            .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://localhost:5000"));

        services.AddScoped<IAdviceSlipService, AdviceSlipService>();
    }
}