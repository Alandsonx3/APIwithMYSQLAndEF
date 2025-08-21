using createAPI.Data;
using createAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace createAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        // Variável que acessa o banco de dados
        private readonly AppDbContext _appDbContext;

        // Construtor que recebe instância do APP DbContext
        public TarefasController(AppDbContext context)
        {
            _appDbContext = context; // Injeção de dependência
        }

        [HttpPost]
        public async Task<IActionResult> AddTarefa(Tarefas Tarefa)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _appDbContext.Tarefas.Add(Tarefa);
            await _appDbContext.SaveChangesAsync();

        return Created("Tarefa Cadastrada!", Tarefa);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarefas>>> GetTarefas()
        {
            var Tarefas = await _appDbContext.Tarefas.ToListAsync();

            return Ok(Tarefas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarefas>> GetTarefa(int id)
        {
            var Tarefa = await _appDbContext.Tarefas.FindAsync(id);

            if (Tarefa == null)
            {
                return NotFound("Personagem não encontrado!");
            }

            return Ok(Tarefa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTarefa(int id, [FromBody] Tarefas TarefaUpdate)
        {
            var TarefaAtual = await _appDbContext.Tarefas.FindAsync(id);

            if (TarefaAtual == null)
            {
                return NotFound("Personagem não encontrado!");
            }

            _appDbContext.Entry(TarefaAtual).CurrentValues.SetValues(TarefaUpdate);

            await _appDbContext.SaveChangesAsync();

            return StatusCode(201, TarefaAtual);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTarefa(int id)
        {
            var Tarefa = await _appDbContext.Tarefas.FindAsync(id);

            if (Tarefa == null)
            {
                return NotFound("Personagem não encontrado!");
            }

            _appDbContext.Tarefas.Remove(Tarefa);

            await _appDbContext.SaveChangesAsync();

            return Ok($"Personagem de ID: {Tarefa.Id} - {Tarefa.Titulo} Excluído!");
        }

    }
}