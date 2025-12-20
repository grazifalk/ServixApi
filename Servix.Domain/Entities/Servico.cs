namespace ServixApi.Domain.Entites;

public class Servico
{
    public int Id { get; set; }

    public int? OrdemId { get; set; }

    public int? ProdutoId { get; set; }

    public string? Descricao { get; set; }

    public virtual Ordem? Ordem { get; set; }

    public virtual Produto? Produto { get; set; }
}
