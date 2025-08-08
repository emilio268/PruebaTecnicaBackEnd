using System;

namespace PruebaTecnica.Servicios;

public interface IServicioGif
{
    Task<string?> BuscarGifAsync(string query);
}
