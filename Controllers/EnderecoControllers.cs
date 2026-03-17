using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projetointegrador.API.Model;
using projetoIntegrador.API.Data;
using projetoIntegrador.API.Models;
using UC10_aula1.Model.DTO;

namespace projetointegrador.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnderecoController : ControllerBase
    {
        private readonly AppDbContext _enderecoDbContext;
        public EnderecoController(AppDbContext context)
        {
            _enderecoDbContext = context;
        }
        [HttpGet("GetAllEndereco")]
        public async Task<IActionResult> GetAllEndereco()
        {
            List<Endereco> listaEnderecos = await _enderecoDbContext.Endereco.ToListAsync();
            return Ok(listaEnderecos);
        }
        [HttpPost("CriarEndereco")]
        public async Task<IActionResult> CriarEndereco([FromBody] CriarEnderecoDTO dadosEndereco)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Clientes? clienteEncontrado = await _enderecoDbContext.Clientes.FirstOrDefaultAsync(cliente => cliente.Id == dadosEndereco.UsuarioId);

            if (clienteEncontrado == null)
            {
                return NotFound($"Cliente com ID {dadosEndereco.UsuarioId} não encontrado.");
            }
            Endereco novoEndereco = new Endereco
            {
                Logradouro = dadosEndereco.Logradouro,
                Numero = dadosEndereco.Numero,
                Complemento = dadosEndereco.Complemento,
                Bairro = dadosEndereco.Bairro,
                Cidade = dadosEndereco.Cidade,
                Estado = dadosEndereco.Estado,
                CEP = dadosEndereco.CEP,
                TipoEndereco = dadosEndereco.TipoEndereco,
                ClienteId = dadosEndereco.UsuarioId
            };
            _enderecoDbContext.Endereco.Add(novoEndereco);
            int resultadoInsercao = await _enderecoDbContext.SaveChangesAsync();
            if (resultadoInsercao > 0)
                return Created();
            return BadRequest("Endereço não foi registrado!");
        }



    }
}

