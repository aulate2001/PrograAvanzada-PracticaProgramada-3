using System.ComponentModel.DataAnnotations;

namespace PracticaProgramada3.Models;

public class Orden
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El equipo es requerido.")]
    [StringLength(100, ErrorMessage = "El equipo no puede superar los 100 caracteres.")]
    public string Equipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del problema es requerida.")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    [Display(Name = "Descripción del problema")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true, ErrorMessage = "El costo estimado debe ser mayor a cero.")]
    [Display(Name = "Costo estimado")]
    public decimal CostoEstimado { get; set; }

    // lo asigna el servicio, nunca el usuario
    public EstadoOrden Estado { get; set; } = EstadoOrden.Pendiente;

    [Display(Name = "Fecha de ingreso")]
    public DateTime FechaIngreso { get; set; }

    // solo tiene valor cuando el estado pasa a entregado
    [Display(Name = "Fecha de entrega")]
    public DateTime? FechaEntrega { get; set; }

    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int TipoServicioId { get; set; }
    public TipoServicio? TipoServicio { get; set; }
}
