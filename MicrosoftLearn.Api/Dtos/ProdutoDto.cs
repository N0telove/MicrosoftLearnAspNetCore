using System.ComponentModel.DataAnnotations;

namespace MicrosoftLearn.Api.Dtos;

public record ProdutoDetailedResponse(
    int Id,
    string Sku,
    string Nome,
    decimal Preco,
    int Estoque,
    int CategoriaId);

public record ProdutoResumeResponse(
    string Sku,
    string Nome,
    decimal Preco,
    int Estoque);

public record CriarProdutoRequest(
    [Required(ErrorMessage = "Código Sku obrigatório.")]
    string Sku,
    [Required(ErrorMessage = "Nome obrigatório.")]
    string Nome,
    [Range(0.01, 99999999.99, ErrorMessage = "Preço deve ser maior que zero.")]
    decimal Preco,
    [Required(ErrorMessage = "Necessário informar a quantia em estoque.")]
    int Estoque,
    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria válida.")]
    int CategoriaId);