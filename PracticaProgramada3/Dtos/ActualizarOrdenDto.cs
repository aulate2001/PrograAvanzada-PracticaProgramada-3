using System.ComponentModel.DataAnnotations;

namespace PracticaProgramada3.Dtos;

// entrada de put, el cliente y el estado no se modifican aqui
public class ActualizarOrdenDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de servicio.")]
    public int TipoServicioId { get; set; }

    [Required(ErrorMessage = "El equipo es requerido.")]
    [StringLength(100)]
    public string Equipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del problema es requerida.")]
    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El costo estimado debe ser mayor a cero.")]
    public decimal CostoEstimado { get; set; }
}
