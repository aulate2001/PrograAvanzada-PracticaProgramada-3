using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PracticaProgramada3.ViewModels;

// formulario de nueva orden, estado y fechas no se piden al usuario
public class OrdenCrearViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de servicio.")]
    [Display(Name = "Tipo de servicio")]
    public int TipoServicioId { get; set; }

    [Required(ErrorMessage = "El equipo es requerido.")]
    [StringLength(100, ErrorMessage = "El equipo no puede superar los 100 caracteres.")]
    public string Equipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del problema es requerida.")]
    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    [Display(Name = "Descripción del problema")]
    public string Descripcion { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El costo estimado debe ser mayor a cero.")]
    [Display(Name = "Costo estimado (₡)")]
    public decimal CostoEstimado { get; set; }

    // listas para los combos, las llena el controlador
    public List<SelectListItem> Clientes { get; set; } = new();
    public List<SelectListItem> TiposServicio { get; set; } = new();
}
