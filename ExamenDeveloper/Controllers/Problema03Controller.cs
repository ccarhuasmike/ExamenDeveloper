using ExamenDeveloper.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamenDeveloper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Problema03Controller : ControllerBase
    {
        // GET: api/moneyparts/build?input=10.50
        [HttpGet("build", Name = "BuildMoneyParts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Build([FromQuery] string input)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                    return BadRequest("Debe ingresar el parámetro query 'input'. Ejemplo: ?input=10.50");

                var service = new MoneyParts();
                var combinations = service.build(input);




                // Serializar el objeto a JSON
                var json = System.Text.Json.JsonSerializer.Serialize(combinations);

                // Convertir a bytes
                var bytes = System.Text.Encoding.UTF8.GetBytes(json);

                // Devolver como archivo descargable
                return File(bytes, "application/json", $"combinaciones_{input.Replace('.', '_')}.json");


            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error interno del servidor.");
            }
        }


    }
}
