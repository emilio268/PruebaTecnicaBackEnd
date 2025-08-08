using System;
using PruebaTecnica.Modelos;
using Microsoft.EntityFrameworkCore;

namespace PruebaTecnica.DB;

public class ProyectoDB(DbContextOptions<ProyectoDB> options) : DbContext(options)
{
    public DbSet<BuscarHistorial> BuscarHistorial { get; set; }
}
