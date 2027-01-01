using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Domain;

public class Categoria
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public bool Ativa { get; private set; }
    public ICollection<Produto> Produtos{ get; private set; } = new HashSet<Produto>();

    public Categoria(string nome, bool ativa = true)
    {
        ArgumentException.ThrowIfNullOrEmpty(nome);

        Nome = nome;
        Ativa = ativa;
    }

    public void AdicionarProduto(Produto produto)
    {
        if (produto is not null)
            Produtos.Add(produto);
    }
}
