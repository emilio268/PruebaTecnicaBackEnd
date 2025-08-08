using System;

namespace PruebaTecnica.Modelos;

public class RespuestaGif
{
    public List<GifDatos> Data { get; set; } = new List<GifDatos>();
    public GifPaginas? Paginas { get; set; }
}

public class GifDatos
{
    public GifImagen Images { get; set; } = new GifImagen();
}

public class GifImagen
{
    public GifOriginal Original { get; set; } = new GifOriginal();
}

public class GifOriginal
{
    public string Url { get; set; } = string.Empty;
}

public class GifPaginas
{
    public int Total { get; set; }
    public int Contador { get; set; }
    public int Des { get; set; }
}
