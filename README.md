# Reverse proxy + Load balance (YARP)

A minimal YARP sample project that starts two backend services and a reverse proxy on .NET 9.

The proxy listens on `http://localhost:5000` and forwards requests to two backend endpoints:

- Backend 1: `http://localhost:5001`
- Backend 2: `http://localhost:5002`

The sample uses YARP configuration loaded in memory and demonstrates a simple load balancing setup.

## Requirements

- .NET 9 SDK
- `Microsoft.ReverseProxy` NuGet package

## Run the sample

From the sample directory:

```powershell
cd d:\Development\TryYarp\LoadBalancingSample
dotnet run
```

Or explicitly:

```powershell
dotnet run --project d:\Development\TryYarp\LoadBalancingSample\LoadBalancingSample.csproj
```

## Test the proxy

Send requests to the proxy endpoint:

```powershell
curl http://localhost:5000/
```

Each request should be proxied to one of the backend services, demonstrating round-robin load balancing.

## Notes

- This sample uses the minimal API style in `Program.cs`.
- The proxy configuration is loaded from an in-memory collection via `builder.Configuration.AddInMemoryCollection(...)`.
- The route and cluster configuration are declared under the `ReverseProxy` section.

## References

- YARP documentation: https://microsoft.github.io/reverse-proxy/
- YARP GitHub repository: https://github.com/dotnet/yarp
- Minimal APIs in .NET: https://learn.microsoft.com/dotnet/core/tutorials/minimal-apis
- .NET 9 SDK installation: https://learn.microsoft.com/dotnet/core/install/windows
