using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// Start two simple backend servers on ports 5001 and 5002
var backend1Builder = WebApplication.CreateBuilder();
    backend1Builder.WebHost.UseUrls("http://localhost:5001");
var backend1 = backend1Builder.Build();
    backend1.MapGet("/", () => Results.Text("Hello from backend 1"));
    _= backend1.RunAsync();

var backend2Builder = WebApplication.CreateBuilder();
    backend2Builder.WebHost.UseUrls("http://localhost:5002");
var backend2 = backend2Builder.Build();
    backend2.MapGet("/", () => Results.Text("Hello from backend 2"));
    _= backend2.RunAsync();


// Proxy app +  Load balance on port 5000
var builder = WebApplication.CreateBuilder(args);
    builder.WebHost.UseUrls("http://localhost:5000");

// In-memory YARP configuration: one route (named by id) + one cluster with two destinations
var inMemoryConfig = new Dictionary<string, string?>
{
    ["ReverseProxy:Routes:route1:ClusterId"] = "cluster1",
    ["ReverseProxy:Routes:route1:Match:Path"] = "/",
    
    ["ReverseProxy:Clusters:cluster1:LoadBalancingPolicy"] = "RoundRobin",

    ["ReverseProxy:Clusters:cluster1:Destinations:destination1:Address"] = "http://localhost:5001/",
    ["ReverseProxy:Clusters:cluster1:Destinations:destination2:Address"] = "http://localhost:5002/",
};

builder.Configuration.AddInMemoryCollection(inMemoryConfig);
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();
app.MapGet("/health", () => Results.Ok("Proxy running"));
app.MapReverseProxy();
app.Run();
