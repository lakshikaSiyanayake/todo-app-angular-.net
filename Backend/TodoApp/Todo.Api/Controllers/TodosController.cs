using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.Api.DTOs;
using Todo.Api.Services;

namespace Todo.Api.Controllers
{
    [Route("api/todos")]
    [ApiController]
    public class TodosController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_todoService.GetAll());
        }

        [HttpPost]
        public IActionResult Post([FromBody] TodoCreateDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Title))
                return BadRequest();

            return Ok(_todoService.Add(dto.Title));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            _todoService.Delete(id);
            return NoContent();
        }

    }
}
