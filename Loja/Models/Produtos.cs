using System;
using System.Collections.Generic;

namespace Loja.Models;

public partial class Produtos
{
    public int ProdutoId { get; set; }

    public string NomeProduto { get; set; } = null!;

    public decimal Preco { get; set; }

    public int? Estoque { get; set; }

    public virtual ICollection<Vendas> Vendas { get; set; } = new List<Vendas>();
}
