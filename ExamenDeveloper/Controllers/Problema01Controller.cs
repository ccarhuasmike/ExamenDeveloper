using ExamenDeveloper.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamenDeveloper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Problema01Controller : ControllerBase
    {
        [HttpGet("{input}", Name = "ChangeString")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(string input)
        {
            try
            {
                string producto = new ChangeString().build(input);                
                return Ok(producto);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error interno del servidor.");
            }
        }
    }
}
