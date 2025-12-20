namespace Servix.Application.DTOs
{
    public class LogAlteracaoStatusDto
    {
        public int Id { get; set; }
        public int? OrdemId { get; set; }
        public string? StatusAntigo { get; set; }
        public string? StatusNovo { get; set; }
        public DateTime? DataAlteracao { get; set; }
    }

}
