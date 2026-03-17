using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using projetoIntegrador.API.Data;
using projetoIntegrador.API.DTO;
using projetoIntegrador.API.Models;

namespace projetointegrador.API.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _clienteDbcontext;

        public ClientesController(AppDbContext context)
        {
            _clienteDbcontext = context;
        }

        // GET - Buscar todos os clientes no banco
        [HttpGet("GetAllClientes")]
        public async Task<IActionResult> GetAllClientes()
        {
            List<Clientes> listaClientes = await _clienteDbcontext.Clientes.ToListAsync();
            return Ok(listaClientes);
        }

        

        // GET por ID
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var clientes = new[]
            {
                new { Id = 1, Nome = "Raí Capinan", Email = "rcapinan978@gmail.com.br"},
                new { Id = 2, Nome = "Alexia Forçada", Email = "marizzza@gmail.com.br"},
                new { Id = 3, Nome = "Maria", Email = "marixxxxxza@gmail.com.br"}
            };

            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return BadRequest(new
                {
                    Erro = true,
                    Mensagem = $"O cliente com id {id} não foi encontrado"
                });
            }

            return Ok(cliente);
        }

        // POST - Criar cliente
        [HttpPost("CriarCliente")]
        public async Task<IActionResult> CriarClientes([FromBody] CriarClienteDTO dadosCliente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verifica se já existe CPF
            Clientes? clienteEncontrado = await _clienteDbcontext.Clientes
                .FirstOrDefaultAsync(c => c.CPF == dadosCliente.CPF);

            if (clienteEncontrado != null)
            {
                return BadRequest("Já existe um cliente com esse CPF");
            }

            Clientes cliente = new Clientes
            {
                Nome = dadosCliente.Nome,
                Email = dadosCliente.Email,
                CPF = dadosCliente.CPF
            };

            _clienteDbcontext.Clientes.Add(cliente);

            int resultadoGravacao = await _clienteDbcontext.SaveChangesAsync();

            if (resultadoGravacao > 0)
            {
                return Created("", cliente);
            }

            return BadRequest("Erro ao criar cliente");
        }
    }
}