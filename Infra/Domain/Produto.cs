using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Domain;

public class Produto
{
    public int Id { get; private set; }
    public string Sku { get; private set; }
    public string Nome { get; private set; }
    public decimal Preco { get; private set; }
    public int Estoque { get; private set; }
    public int CategoriaId { get; private set; }
    public Categoria? Categoria { get; private set; }

    public Produto(int id, string sku, string nome,
        decimal preco, int estoque, int categoriaId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(id, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(preco, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(estoque, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(categoriaId, 0);
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);


        Id = id;
        Sku = sku;
        Nome = nome;
        Preco = preco;
        Estoque = estoque;
        CategoriaId = categoriaId;
    }

    public void AtualizarPreco(decimal preco)
    {
        if (preco <= 0)
            throw new ArgumentOutOfRangeException(nameof(preco), "Preço inválido.");
        Preco = preco;
    }

    public void BaixaNoEstoque(int quantidadeSaida)
    {
        if (quantidadeSaida <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantidadeSaida), "Quantidade inválida.");
        Estoque -= quantidadeSaida;
    }

    public void EntradaNoEstoque(int quantidadeEntrada)
    {
        if (quantidadeEntrada <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantidadeEntrada), "Quantidade inválida.");
        Estoque += quantidadeEntrada;
    }
}
