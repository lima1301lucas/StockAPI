using System.ComponentModel.DataAnnotations.Schema;

namespace StockAPI.Models
{
    public class Produto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Descricao {  get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Preco { get; set; }

        public int QuantidadeEstoque { get; set; }
    }
}
