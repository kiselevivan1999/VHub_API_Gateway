using VHub.ApiGateway.WebApi;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

services.AddServices(configuration);


var app = builder.Build();

app.MapHealthChecks("/health");
app.MapReverseProxy();

app.Run();
