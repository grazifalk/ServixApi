namespace Servix.Application.DTOs
{
    public class OrdemDto
    {
        public int Id { get; set; }
        public int? ClienteId { get; set; }
        public int? TecnicoId { get; set; }
        public DateTime? DataAbertura { get; set; }
        public DateTime? DataConclusao { get; set; }
        public string? Status { get; set; }
    }

}
