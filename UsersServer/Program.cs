using UsersServer.Interceptors;
using UsersServer.Sercices;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(7152, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<ErrorHandlingInterceptor>();
});

var app = builder.Build();

app.MapGrpcService<UserServiceImpl>();
app.MapGet("/", () => "gRPC Serveris running on port 7152");

app.Run();
