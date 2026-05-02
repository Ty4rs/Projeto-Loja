using System;
using System.Collections.Generic;

namespace Loja.Models;

public partial class Vendas
{
    public int VendaId { get; set; }

    public int UsuarioId { get; set; }

    public int ProdutoId { get; set; }

    public DateTime? DataVenda { get; set; }

    public int Quantidade { get; set; }

    public virtual Produtos Produto { get; set; } = null!;

    public virtual Usuarios Usuario { get; set; } = null!;
}
