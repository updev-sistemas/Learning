namespace Learning.Endpoints.v3;

public static class MensagemEndpointsV3
{
    public static void MapMensagemV3(this IEndpointRouteBuilder app)
    {
        app.MapGet("/mensagem", () =>
            Results.Ok(new { msg = "Versão 3" }))
            .RequireAuthorization();
    }

    public static void MapPostV3(this IEndpointRouteBuilder app)
    {
        app.MapPost("/mensagem", () =>
            Results.Ok(new { msg = "Versão 3" }))
            .RequireAuthorization();
    }
}