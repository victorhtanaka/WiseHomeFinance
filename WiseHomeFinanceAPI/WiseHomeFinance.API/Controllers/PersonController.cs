using Microsoft.AspNetCore.Mvc;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Application.Interfaces;

namespace WiseHomeFinance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Controlador de pessoas.
    // Expõe operações de cadastro, edição, exclusão e consulta de totais por pessoa.
    public class PersonController : ControllerBase
    {
        private readonly IPersonApplicationService _personApplicationService;

        public PersonController(IPersonApplicationService personApplicationService)
        {
            _personApplicationService = personApplicationService;
        }

        // Retorna todas as pessoas cadastradas.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonDTO>>> GetAll()
        {
            return Ok(await _personApplicationService.GetAll());
        }

        // Busca uma pessoa pelo identificador.
        [HttpGet("{id}")]
        public async Task<ActionResult<PersonDTO>> GetById(int id)
        {
            var person = await _personApplicationService.GetById(id);
            if (person == null) return NotFound();
            return Ok(person);
        }

        // Cria uma nova pessoa e retorna o recurso criado.
        [HttpPost]
        public async Task<ActionResult<PersonDTO>> Create(PersonDTO personDto)
        {
            var created = await _personApplicationService.Add(personDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // Atualiza uma pessoa existente.
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PersonDTO personDto)
        {
            if (id != personDto.Id) return BadRequest();
            await _personApplicationService.Update(personDto);
            return NoContent();
        }

        // Exclui uma pessoa pelo identificador.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _personApplicationService.Remove(id);
            return NoContent();
        }

        // Retorna os totais por pessoa e o consolidado geral.
        [HttpGet("totals")]
        public async Task<ActionResult<GeneralTotalsDTO>> GetTotals()
        {
            return Ok(await _personApplicationService.GetTotals());
        }
    }
}