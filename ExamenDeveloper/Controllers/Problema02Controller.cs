using ExamenDeveloper.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamenDeveloper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Problema02Controller : ControllerBase
    {
        [HttpPost("build", Name = "BuildOrderRange")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Build([FromBody] List<int> input)
        {
            try
            {
                var result = new OrderRange().build(input);
                
                return Ok(new
                {
                    pares = result.Pares,
                    impares = result.Impares
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error interno del servidor.");
            }
        }
    }
}
