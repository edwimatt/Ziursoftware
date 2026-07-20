using Microsoft.AspNetCore.Mvc;

namespace Ziursoftware_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientosController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var datos = new[]
            {
                new { Grupo = "A", Equipo = "México", Victorias = "3", Puntos = "9" },
                new { Grupo = "A", Equipo = "Sudafrica", Victorias = "1", Puntos = "4" },
                new { Grupo = "B", Equipo = "Suiza", Victorias = "2", Puntos = "7" },
                new { Grupo = "B", Equipo = "Canada", Victorias = "1", Puntos = "4" },
                new { Grupo = "C", Equipo = "Brasil", Victorias = "2", Puntos = "7" },
                new { Grupo = "C", Equipo = "Marruecos", Victorias = "2", Puntos = "7" },
                new { Grupo = "D", Equipo = "EE.UU", Victorias = "2", Puntos = "6" },
                new { Grupo = "D", Equipo = "Australia", Victorias = "1", Puntos = "4" },
                new { Grupo = "E", Equipo = "Alemania", Victorias = "2", Puntos = "6" },
                new { Grupo = "E", Equipo = "Costa de Marfil", Victorias = "2", Puntos = "7" },
                new { Grupo = "F", Equipo = "Paises Bajos", Victorias = "1", Puntos = "5" },
                new { Grupo = "F", Equipo = "Japon", Victorias = "1", Puntos = "9" },
                new { Grupo = "G", Equipo = "Belgica", Victorias = "1", Puntos = "5" },
                new { Grupo = "G", Equipo = "Egipto", Victorias = "1", Puntos = "5" },
                new { Grupo = "H", Equipo = "España", Victorias = "2", Puntos = "7" },
                new { Grupo = "H", Equipo = "Cabo Verde", Victorias = "0", Puntos = "3" },
                new { Grupo = "I", Equipo = "Francia", Victorias = "3", Puntos = "9" },
                new { Grupo = "I", Equipo = "Noruega", Victorias = "2", Puntos = "6" },
                new { Grupo = "J", Equipo = "Argentina", Victorias = "3", Puntos = "9" },
                new { Grupo = "J", Equipo = "Austria", Victorias = "1", Puntos = "4" },
                new { Grupo = "K", Equipo = "Colombia", Victorias = "2", Puntos = "7" },
                new { Grupo = "K", Equipo = "Portugal", Victorias = "1", Puntos = "5" },
                new { Grupo = "L", Equipo = "Inglaterra", Victorias = "2", Puntos = "7" },
                new { Grupo = "L", Equipo = "Croacia", Victorias = "2", Puntos = "6" }
            };

            return Ok(datos);
        }
    }
}
