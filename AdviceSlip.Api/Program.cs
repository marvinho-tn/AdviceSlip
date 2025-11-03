using AdviceSlip.Lib.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLibServices();

var app = builder.Build();



app.Run();