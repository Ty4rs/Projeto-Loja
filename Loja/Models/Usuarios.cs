using System;
using System.Collections.Generic;

namespace Loja.Models;

public partial class Usuarios
{
    public int UsuarioId { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime? DataCadastro { get; set; }

    public virtual ICollection<Vendas> Vendas { get; set; } = new List<Vendas>();
}
