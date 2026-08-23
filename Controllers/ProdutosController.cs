using Microsoft.AspNetCore.Mvc;
using StockAPI.Data;
using StockAPI.Models;
using StockAPI.DTOs;
using Microsoft.EntityFrameworkCore;
using System;

namespace StockAPI.Controllers
{
    [ApiController]
    [Route("api/v1/produtos")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public ProdutosController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return await _appDbContext.Produtos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetProdutoById(int id)
        {
            var produto = await _appDbContext.Produtos.FindAsync(id);

            if (produto == null)
            {
                return NotFound();
            }
            return produto;
        }

        [HttpPost]
        public async Task<IActionResult> AddProduto(ProdutoCreateDto dto)
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                QuantidadeEstoque = dto.QuantidadeEstoque
            };

            _appDbContext.Produtos.Add(produto);
            await _appDbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProdutoById), new { id = produto.Id }, produto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduto(int id, [FromBody] ProdutoUpdateDto dto)
        {
            var produto = await _appDbContext.Produtos.FindAsync(id);
            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao;
            produto.Preco = dto.Preco;
            produto.QuantidadeEstoque = dto.QuantidadeEstoque;

            await _appDbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchProduto(int id, [FromBody] ProdutoPatchDto dto)
        {
            var produto = await _appDbContext.Produtos.FindAsync(id);
            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            if (dto.Nome != null)
            {
                produto.Nome = dto.Nome;
            }
            if (dto.Descricao != null)
            {
                produto.Descricao = dto.Descricao;
            }
            if (dto.Preco.HasValue)
            {
                produto.Preco = dto.Preco.Value;
            }
            if (dto.QuantidadeEstoque.HasValue)
            {
                produto.QuantidadeEstoque = dto.QuantidadeEstoque.Value;
            }

            await _appDbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Produto>> DeleteProduto(int id)
        {
            var produto = await _appDbContext.Produtos.FindAsync(id);

            if (produto == null)
            {
                return NotFound();
            }

            _appDbContext.Produtos.Remove(produto);
            await _appDbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
