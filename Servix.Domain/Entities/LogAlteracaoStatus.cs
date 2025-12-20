namespace ServixApi.Domain.Entites;

public class LogAlteracaoStatus
{
    public int Id { get; set; }

    public int? OrdemId { get; set; }

    public string? StatusAntigo { get; set; }

    public string? StatusNovo { get; set; }

    public DateTime? DataAlteracao { get; set; }
}
