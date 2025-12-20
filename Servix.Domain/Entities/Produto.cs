namespace ServixApi.Domain.Entites;

public class Produto
{
    public int Id { get; set; }

    public string? Nome { get; set; }

    public string? Descricao { get; set; }

    public virtual ICollection<Servico> Servicos { get; set; } = new List<Servico>();
}
