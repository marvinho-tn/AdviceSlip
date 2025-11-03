using AdviceSlip.Lib.Configuration;
using AdviceSlip.Lib.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLibServices();

var app = builder.Build();

app.MapGet("/conselhos", async svc =>
{
    var service = svc.RequestServices.GetRequiredService<IAdviceSlipService>();
    var response = new AdviceSlipResponse(await service.GetSlipAdviceAsync("pt-br"));
    
    TypedResults.Ok(response);
});

app.Run();

record AdviceSlipResponse(string Advice);