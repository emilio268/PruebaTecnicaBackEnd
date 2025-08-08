using System;
using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Modelos;

public class BuscarHistorial
{
    [Key]
    public int IdHistorial { get; set; }
    public string FactCompleto { get; set; } = string.Empty;
    public string QueryPalabra { get; set; } = string.Empty;
    public string GifUrl { get; set; } = string.Empty;
    public DateTime FechaBusqueda { get; set; }

}
