using System;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Servicios;
using Microsoft.AspNetCore.Authorization;

namespace PruebaTecnica.Controladores;

[Authorize]
[ApiController]
[Route("api/fact")]
public class FactControlador(IServicioFact ServicioFact, IServicioGif ServicioGif, IServicioHistorial ServicioHistorial) : ControllerBase
{
    private readonly IServicioFact _ServicioFact = ServicioFact;
    private readonly IServicioGif _ServicioGif = ServicioGif;
    private readonly IServicioHistorial _ServicioHistorial = ServicioHistorial;

    [HttpGet]
    public async Task<IActionResult> GenerarAleatorioFactAsync()
    {
        var fact = await _ServicioFact.GenerarAleatorioFactAsync();
        if (fact == null)
        {
            return NotFound("No se pudo obtener un dato de gato.");
        }

        var query = string.Join(" ", fact.Fact.Split(' ').Take(3));
        var gifUrl = await _ServicioGif.BuscarGifAsync(query);

        if (gifUrl != null)
        {
            var EntradaHistorial = new Modelos.BuscarHistorial
            {
                FechaBusqueda = DateTime.UtcNow,
                FactCompleto = fact.Fact,
                QueryPalabra = query,
                GifUrl = gifUrl
            };
            await _ServicioHistorial.GuardarBusquedaAsync(EntradaHistorial);
        }

        return Ok(new { fact = fact.Fact, gifUrl = gifUrl });
    }
}
