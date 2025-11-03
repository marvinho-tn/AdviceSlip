using AdviceSlip.Api.Configuration;
using AdviceSlip.Lib.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = HostConfiguration.Build(args);
var service = host.Services.GetRequiredService<IAdviceSlipService>();
var advice = service.GetSlipAdviceAsync("pt-br").Result;

Console.WriteLine();
Console.WriteLine($"Conselho do momento: {advice}");
Console.WriteLine();

await host.RunAsync();