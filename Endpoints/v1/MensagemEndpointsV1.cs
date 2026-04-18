namespace Learning.Endpoints.v1;

public static class MensagemEndpointsV1
{
    public static void MapMensagemV1(this IEndpointRouteBuilder app)
    {
        app.MapGet("/mensagem", () =>
            Results.Ok(new { msg = "Versão 1" }));
    }
}