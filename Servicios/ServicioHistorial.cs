using System;
using PruebaTecnica.Modelos;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.DB;

namespace PruebaTecnica.Servicios;

public class ServicioHistorial(ProyectoDB context) : IServicioHistorial
{
    private readonly ProyectoDB _context = context;

    public async Task GuardarBusquedaAsync(BuscarHistorial search)
    {
        _context.BuscarHistorial.Add(search);
        await _context.SaveChangesAsync();
    }

    public async Task<List<BuscarHistorial>> TraerHistorialAsync()
    {
        return await _context.BuscarHistorial.OrderByDescending(h => h.FechaBusqueda).ToListAsync();
    }
}
