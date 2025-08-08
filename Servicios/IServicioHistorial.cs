using System;
using PruebaTecnica.Modelos;

namespace PruebaTecnica.Servicios;

public interface IServicioHistorial
{
    Task GuardarBusquedaAsync(BuscarHistorial search);
    Task<List<BuscarHistorial>> TraerHistorialAsync();
}
