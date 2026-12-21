using ApiGateway.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("YARP"));

builder.Services.AddHealthChecks();

var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();
app.MapReverseProxy();
app.MapHealthChecks("/health");

app.Run();
