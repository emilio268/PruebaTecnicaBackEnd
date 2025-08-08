using System;
using PruebaTecnica.Modelos;

namespace PruebaTecnica.Servicios;

public interface IServicioFact
{
    Task<CatFact?> GenerarAleatorioFactAsync();
}
