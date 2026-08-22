namespace StockAPI.DTOs
{
    public record ProdutoCreateDto(
        string Nome,
        string? Descricao,
        decimal Preco,
        int QuantidadeEstoque
    );
}
