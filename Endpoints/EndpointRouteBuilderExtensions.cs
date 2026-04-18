using Asp.Versioning;
using Asp.Versioning.Builder;
using Learning.Endpoints.v1;
using Learning.Endpoints.v2;
using Learning.Endpoints.v3;

namespace Learning.Endpoints;

public static class EndpointRouteBuilderExtensions
{
    public static void MapV1Endpoints(this IEndpointRouteBuilder app)
    {
        var version = 1;
        var versionSet = BuildVersionSet(app, version);

        var group = app.MapGroup($"/api/v{version}")
            .WithApiVersionSet(versionSet)
            .MapToApiVersion(version, 0)
            .WithGroupName($"v{version}");

        group.MapMensagemV1();
    }

    public static void MapV2Endpoints(this IEndpointRouteBuilder app)
    {
        var version = 2;
        var versionSet = BuildVersionSet(app, version);

        var group = app.MapGroup($"/api/v{version}")
            .WithApiVersionSet(versionSet)
            .MapToApiVersion(version, 0)
            .WithGroupName($"v{version}");

        group.MapMensagemV2();
    }

    public static void MapV3Endpoints(this IEndpointRouteBuilder app)
    {
        var version = 3;        
        var versionSet = BuildVersionSet(app, version);

        var group = app.MapGroup($"/api/v{version}")
            .WithApiVersionSet(versionSet)
            .MapToApiVersion(version, 0)
            .WithGroupName($"v{version}");

        group.MapMensagemV3();
        group.MapPostV3();
    }

    private static ApiVersionSet BuildVersionSet(IEndpointRouteBuilder app, int version)
    {
        var versionSet = app.NewApiVersionSet()
            .HasApiVersion(new ApiVersion(version, 0))
            .Build();

        return versionSet;
    } 
}