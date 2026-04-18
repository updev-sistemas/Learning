namespace Learning.Endpoints.v2;

public static class MensagemEndpointsV2
{
    public static void MapMensagemV2(this IEndpointRouteBuilder app)
    {
        app.MapGet("/mensagem", () =>
            Results.Ok(new { msg = "Versão 2" }))
            .RequireAuthorization();
    }
}