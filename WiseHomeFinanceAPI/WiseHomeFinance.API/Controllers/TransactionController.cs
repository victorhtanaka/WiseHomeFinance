using Microsoft.AspNetCore.Mvc;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Application.Interfaces;
using WiseHomeFinance.Domain.Exceptions;

namespace WiseHomeFinance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Controlador de transações.
    // Responsável por listar, consultar e cadastrar movimentações financeiras.
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionApplicationService _transactionApplicationService;

        public TransactionController(ITransactionApplicationService transactionApplicationService)
        {
            _transactionApplicationService = transactionApplicationService;
        }

        // Retorna todas as transações com dados de relacionamento (pessoa e categoria).
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDTO>>> GetAll()
        {
            return Ok(await _transactionApplicationService.GetAll());
        }

        // Busca uma transação pelo identificador.
        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionDTO>> GetById(int id)
        {
            var transaction = await _transactionApplicationService.GetById(id);
            if (transaction == null) return NotFound();
            return Ok(transaction);
        }

        // Cria uma nova transação.
        // Regras de negócio violadas retornam HTTP 400 com a mensagem da exceção de domínio.
        [HttpPost]
        public async Task<ActionResult<TransactionDTO>> Create(TransactionDTO transactionDto)
        {
            try
            {
                var created = await _transactionApplicationService.Add(transactionDto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Atualiza uma transação existente.
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TransactionDTO transactionDto)
        {
            if (id != transactionDto.Id) return BadRequest();
            
            await _transactionApplicationService.Update(transactionDto);
            return NoContent();
        }

        // Exclui uma transação pelo identificador.
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _transactionApplicationService.Remove(id);
            return NoContent();
        }
    }
}