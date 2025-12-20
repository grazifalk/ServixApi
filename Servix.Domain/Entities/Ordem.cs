namespace ServixApi.Domain.Entites;
public class Ordem
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int TecnicoId { get; set; }
    public DateTime DataAbertura { get; set; }
    public DateTime? DataConclusao { get; set; }
    public string Status { get; set; } = string.Empty;
    public Cliente? Cliente { get; set; }
    public Tecnico? Tecnico { get; set; }
    public virtual ICollection<Servico> Servicos { get; set; } = new List<Servico>();
}
