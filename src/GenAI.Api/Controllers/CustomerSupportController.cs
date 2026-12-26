using GenAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GenAI.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerSupportController : ControllerBase
    {
        private readonly ICustomerSupportService _customerSupportService;

        public CustomerSupportController(
            ICustomerSupportService customerSupportService)
        {
            _customerSupportService = customerSupportService;
        }

        [HttpPost]
        public async Task<IActionResult> Ask(
            [FromBody] CustomerSupportRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message cannot be empty.");

            var response =
                await _customerSupportService.GetResponseAsync(
                    request.Message);

            return Ok(new
            {
                assistant = "ForexAssist AI",
                question = request.Message,
                response
            });
        }
    }

    public record CustomerSupportRequest(string Message);

}

