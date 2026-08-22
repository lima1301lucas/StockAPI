namespace StockAPI.DTOs
{
    public record ProdutoUpdateDto(
        string Nome,
        string? Descricao,
        decimal Preco,
        int QuantidadeEstoque
    );
}
