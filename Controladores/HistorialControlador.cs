using System;
using PruebaTecnica.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace PruebaTecnica.Controladores;

[Authorize]
[ApiController]
[Route("api/history")]
public class HistorialControlador(IServicioHistorial historyService) : ControllerBase
{
    private readonly IServicioHistorial _historyService = historyService;

    [HttpGet]
    public async Task<IActionResult> GetHistory()
    {
        var history = await _historyService.TraerHistorialAsync();
        return Ok(history);
    }
}
