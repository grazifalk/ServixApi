namespace Servix.Application.DTOs
{
    public class ServicoDto
    {
        public int Id { get; set; }
        public int? OrdemId { get; set; }
        public int? ProdutoId { get; set; }
        public string? Descricao { get; set; }
    }
}
