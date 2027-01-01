using Infra.Domain;
using Infra.Infra.Data;
using Microsoft.EntityFrameworkCore;
using MicrosoftLearn.Api.Dtos;

namespace MicrosoftLearn.Api.Endpoints;

public static class ProdutosEndpoints
{
    public static void MapProdutosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/produtos")
            .WithTags("Produtos");

        group.MapGet("/", async (AppDbContext context, int? categoriaId) =>
        {
            var query = context.Produto.AsNoTracking();
            
            if (categoriaId.HasValue)
                query = query.Where(p => p.CategoriaId == categoriaId.Value);

            var produtos = await query
                .Select(p => new ProdutoResumeResponse(
                    Sku: p.Sku,
                    Nome: p.Nome,
                    Preco: p.Preco,
                    Estoque: p.Estoque)).ToListAsync();

            return Results.Ok(produtos);
        });

        group.MapGet("/{id}", async (AppDbContext context, int id) =>
        {
            var produto = await context.Produto
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProdutoDetailedResponse(
                Id: p.Id,
                Sku: p.Sku,
                Nome: p.Nome,
                Preco: p.Preco,
                Estoque: p.Estoque,
                CategoriaId: p.CategoriaId))
            .FirstOrDefaultAsync();

            return produto is null ? Results.NotFound() : Results.Ok(produto);
        }).WithName("GetProdutoPorId");

        group.MapPost("/", async (AppDbContext context, CriarProdutoRequest request, CancellationToken ct = default) =>
        {
            if (await context.Produto.AnyAsync(p => p.Sku == request.Sku, ct))
                return Results.Conflict(new { sku = $"Sku já existente - {request.Sku}." });

            if (!await context.Categoria.AnyAsync(c => c.Id == request.CategoriaId, ct))
                return Results.Conflict(new { id = $"Id inexistente: {request.CategoriaId}." });


            var produto = new Produto(request.Sku, request.Nome, request.Preco, request.Estoque, request.CategoriaId);

            context.Produto.Add(produto);
            var linhasAfetadas = await context.SaveChangesAsync(ct);

            if (linhasAfetadas == 0)
                return Results.Problem(
                    detail: "Não foi possível realizar o cadastro do produto no Banco de Dados.",
                    statusCode: StatusCodes.Status500InternalServerError);

            var response = new ProdutoDetailedResponse(
                produto.Id, produto.Sku, produto.Nome, produto.Preco, produto.Estoque, produto.CategoriaId);

            return Results.CreatedAtRoute("GetProdutoPorId", new { id = produto.Id }, response);
        });

        group.MapDelete("/{id}", async (AppDbContext context, int id, CancellationToken ct) =>
        {
            var deleted = await context.Produto
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync(ct);

            return deleted == 0 ? Results.NotFound() : Results.NoContent();
        });
    }
}