namespace ServixApi.Domain.Entites;

public class Tecnico
{
    public int Id { get; set; }

    public string? Nome { get; set; }

    public string? Especialidade { get; set; }

    public virtual ICollection<Ordem> Ordens { get; set; } = new List<Ordem>();
}
