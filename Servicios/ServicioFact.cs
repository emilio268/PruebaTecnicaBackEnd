using System;
using PruebaTecnica.Modelos;

namespace PruebaTecnica.Servicios;

public class ServicioFact(HttpClient httpClient) : IServicioFact
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<CatFact?> GenerarAleatorioFactAsync()
    {
        var respuesta = await _httpClient.GetFromJsonAsync<CatFact>("https://catfact.ninja/fact");
        return respuesta;
    }
}
