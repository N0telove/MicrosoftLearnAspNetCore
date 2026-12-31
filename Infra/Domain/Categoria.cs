using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Domain;

public class Categoria
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public bool Ativa { get; private set; }
    public ICollection<Produto> Produtos{ get; private set; } = Array.Empty<Produto>();

    public Categoria(int id, string nome, bool ativa = true)
    {
        ArgumentException.ThrowIfNullOrEmpty(nome);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(id, 0);

        Id = id;
        Nome = nome;
        Ativa = ativa;
    }

    public void AdicionarProduto(Produto produto)
    {
        if (produto is not null)
            Produtos.Add(produto);
    }
}
