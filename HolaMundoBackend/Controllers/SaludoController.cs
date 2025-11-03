using Microsoft.AspNetCore.Mvc;

namespace HolaMundoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaludoController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetSaludo()
        {
            var saludo = new
            {
                Mensaje = "¡Hola Mundo desde .NET!",
                Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            
            return Ok(saludo);
        }

        [HttpPost]
        public IActionResult PostSaludo([FromBody] string nombre)
        {
            var saludoPersonalizado = new
            {
                Mensaje = $"¡Hola {nombre}! Bienvenido al mundo .NET + Angular",
                Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            
            return Ok(saludoPersonalizado);
        }
    }
}