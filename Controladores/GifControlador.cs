using System;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Servicios;
using Microsoft.AspNetCore.Authorization;

namespace PruebaTecnica.Controladores;

[Authorize]
[ApiController]
[Route("api/gif")]
public class GifControlador(IServicioGif giphyService) : ControllerBase
{
    private readonly IServicioGif _giphyService = giphyService;

    [HttpGet]
    public async Task<IActionResult> SearchGif([FromQuery] string query)
    {
        if (string.IsNullOrEmpty(query))
        {
            return BadRequest(new { gifUrl = (string?)null, message = "El parámetro 'query' es requerido." });
        } //Debug no gif disponible

        var gifUrl = await _giphyService.BuscarGifAsync(query);
        if (gifUrl == null)
        {
            return Ok(new { gifUrl = (string?)null, message = "No se encontró ningún gif para la consulta." });
        } //Debug no gif disponible

        return Ok(new { gifUrl });
    }
}
