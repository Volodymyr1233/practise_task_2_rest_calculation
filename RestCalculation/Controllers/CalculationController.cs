using Microsoft.AspNetCore.Mvc;

namespace RestCalculation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculationController : Controller
    {

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] CalculationRequest calculationRequest)
        {
            try
            {
                int result = await Services.CalculationXMLRequests.AddNumbersXML(calculationRequest.A, calculationRequest.B);
                return Ok(new {AddResult = result});
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("subtract")]
        public async Task<IActionResult> Subtract([FromBody] CalculationRequest calculationRequest)
        {
            try
            {
                int result = await Services.CalculationXMLRequests.SubtractNumbersXML(calculationRequest.A, calculationRequest.B);
                return Ok(new { SubtractResult = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("multiply")]
        public async Task<IActionResult> Multiply([FromBody] CalculationRequest calculationRequest)
        {
            try
            {
                int result = await Services.CalculationXMLRequests.MultiplyNumbersXML(calculationRequest.A, calculationRequest.B);
                return Ok(new { MultiplyResult = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        public class CalculationRequest
        {
            public int A { get; set; }
            public int B { get; set; }
        }
    }
}
