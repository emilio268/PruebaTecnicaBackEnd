using System;
using System.Web;
using PruebaTecnica.Modelos;
using Microsoft.Extensions.Configuration;

namespace PruebaTecnica.Servicios;

public class ServicioGif(HttpClient httpClient, IConfiguration configuration) : IServicioGif
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string _giphyApiKey = configuration["Giphy:ApiKey"] ??
                       throw new InvalidOperationException("Giphy API Key no configurada.");

    public async Task<string?> BuscarGifAsync(string query)
    {
        var ConsultaQ = HttpUtility.UrlEncode(query);
        var url = $"https://api.giphy.com/v1/gifs/search?api_key={_giphyApiKey}&q={ConsultaQ}&limit=1";

        var RespuestaG = await _httpClient.GetFromJsonAsync<RespuestaGif>(url);

        return RespuestaG?.Data.FirstOrDefault()?.Images.Original.Url;
    }
}
