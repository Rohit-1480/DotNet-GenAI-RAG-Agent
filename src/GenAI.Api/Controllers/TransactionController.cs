using GenAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace GenAI.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionStatusService _transactionStatusService;

        public TransactionController(
            ITransactionStatusService transactionStatusService)
        {
            _transactionStatusService = transactionStatusService;
        }

        [HttpGet("{reference}")]
        public async Task<IActionResult> GetStatus(string reference)
        {
            var transaction = await _transactionStatusService
                .GetTransactionByReferenceAsync(reference);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "No demonstration transaction found."
                });
            }

            return Ok(new
            {
                assistant = "ForexAssist AI",
                demoData = true,
                transaction.TransactionReference,
                transaction.DestinationCountry,
                transaction.CurrencyCode,
                transaction.Amount,
                transaction.Status,
                transaction.UpdatedAt
            });
        }
    }
}
