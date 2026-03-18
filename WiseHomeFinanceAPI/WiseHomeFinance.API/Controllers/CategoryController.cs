using Microsoft.AspNetCore.Mvc;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Application.Interfaces;

namespace WiseHomeFinance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Controlador de categorias.
    // Centraliza o CRUD de categorias e a consulta de totais por categoria.
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryApplicationService _categoryApplicationService;

        public CategoryController(ICategoryApplicationService categoryApplicationService)
        {
            _categoryApplicationService = categoryApplicationService;
        }

        // Retorna todas as categorias cadastradas.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetAll()
        {
            return Ok(await _categoryApplicationService.GetAll());
        }

        // Retorna os totais de receitas, despesas e saldo por categoria,
        // além do consolidado geral do sistema.
        [HttpGet("totals")]
        public async Task<ActionResult<GeneralCategoryTotalsDTO>> GetTotals()
        {
            return Ok(await _categoryApplicationService.GetCategoryTotals());
        }

        // Busca uma categoria pelo identificador.
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDTO>> GetById(int id)
        {
            var category = await _categoryApplicationService.GetById(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        // Cria uma nova categoria e retorna o recurso criado.
        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> Create(CategoryDTO categoryDto)
        {
            var created = await _categoryApplicationService.Add(categoryDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // Atualiza uma categoria existente.
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CategoryDTO categoryDto)
        {
            if (id != categoryDto.Id) return BadRequest();
            await _categoryApplicationService.Update(categoryDto);
            return NoContent();
        }

        // Exclui uma categoria pelo identificador.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryApplicationService.Remove(id);
            return NoContent();
        }
    }
}
