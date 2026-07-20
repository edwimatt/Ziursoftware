using System.Net.Http.Json;
using Ziursoftware_App.Models;

namespace Ziursoftware_App.Services
{
    public class MovimientoService
    {
        private readonly HttpClient _http;

        public MovimientoService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Movimiento>> ObtenerMovimientosAsync()
        {
        // Usar la BaseAddress configurada en el HttpClient y manejo básico de errores
        try
        {
            var datos = await _http.GetFromJsonAsync<List<Movimiento>>("movimientos");
            return datos ?? new List<Movimiento>();
        }
        catch (Exception)
        {
            // En caso de error de red/serialización devolvemos lista vacía
            return new List<Movimiento>();
        }
        }
    }
}
