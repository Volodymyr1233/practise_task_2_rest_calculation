using Microsoft.AspNetCore.Mvc;
using RestCalculation.Services;

namespace RestCalculation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalculationController : Controller
    {
        private readonly DatabaseConnection dbConnection;

        public CalculationController(DatabaseConnection dbConnection)
        {
            this.dbConnection = dbConnection;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] CalculationRequest calculationRequest)
        {
            try
            {
                int result = await Services.CalculationXMLRequests.AddNumbersXML(calculationRequest.A, calculationRequest.B);
                dbConnection.InsertCalculation(new Services.CalculationRecord()
                {
                    first_num = calculationRequest.A,
                    second_num = calculationRequest.B,
                    operation = "+",
                    result = result,
                });
                return Ok(new {Result = result});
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
                dbConnection.InsertCalculation(new Services.CalculationRecord()
                {
                    first_num = calculationRequest.A,
                    second_num = calculationRequest.B,
                    operation = "-",
                    result = result,
                });
                return Ok(new { Result = result });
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
                dbConnection.InsertCalculation(new Services.CalculationRecord()
                {
                    first_num = calculationRequest.A,
                    second_num = calculationRequest.B,
                    operation = "*",
                    result = result,
                });
                return Ok(new { Result = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            try
            {
                var history = dbConnection.GetCalculationHistory();
                return Ok(history);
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
