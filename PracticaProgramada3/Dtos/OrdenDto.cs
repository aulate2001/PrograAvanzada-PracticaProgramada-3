using PracticaProgramada3.Models;

namespace PracticaProgramada3.Dtos;

// respuesta json de la api, el js depende de estos nombres
public class OrdenDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int TipoServicioId { get; set; }
    public string TipoServicioNombre { get; set; } = string.Empty;
    public string Equipo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal CostoEstimado { get; set; }
    public EstadoOrden Estado { get; set; }
    public string EstadoTexto { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaEntrega { get; set; }
}
