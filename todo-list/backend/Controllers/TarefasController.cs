using Microsoft.AspNetCore.Mvc;
using TodoList.Services;

namespace TodoList.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly TarefaService _service;

        public TarefasController(TarefaService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Listar() => Ok(_service.Listar());

        [HttpPost]
        public IActionResult Adicionar([FromBody] string nome)
            => Ok(_service.Adicionar(nome));

        [HttpPut("{id}/concluir")]
        public IActionResult Concluir(int id)
            => _service.Concluir(id) ? Ok() : NotFound();

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
            => _service.Excluir(id) ? Ok() : NotFound();
    }
}
