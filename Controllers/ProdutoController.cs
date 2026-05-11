using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using api.Models;

namespace api.ProdutoControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3550 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 150 }
        };
[HttpGet]
public ActionResult<List<Produto>> Get()
{
    return Ok(produtos);
}

[HttpGet("{id}")]
public ActionResult<Produto> GetPorId(int id)
{
    var produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
    {
        return NotFound();
    }

    return Ok(produto);
}

    [HttpPost]
    public ActionResult<Produto> Criar(Produto novoProduto)
    {
        novoProduto.Id = produtos.Count > 0
            ? produtos.Max(p => p.Id) + 1
            : 1;

        produtos.Add(novoProduto);

        return CreatedAtAction(
            nameof(GetPorId),
            new { id = novoProduto.Id },
            novoProduto
        );
    }
    [HttpPut("{Id}")]

    public IActionResult Put(int id,[FromBody] Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p=>p.Id==id);
            if(produto is null)
            return NotFound("Produtos nao encontrado");

            produto.Nome = produtoAtualizado.Nome;
            produto.Preco = produtoAtualizado.Preco;
            return Ok(produto);
        }

            [HttpDelete("{Id}")]

    public IActionResult Delete(int id)
        {
            var produto = produtos.FirstOrDefault(p=>p.Id==id);
            if(produto is null)
            return NotFound("Produtos nao encontrado");

            produtos.Remove(produto);
            return NoContent();
        }
    }
}