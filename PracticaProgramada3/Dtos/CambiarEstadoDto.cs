using System.ComponentModel.DataAnnotations;
using PracticaProgramada3.Models;

namespace PracticaProgramada3.Dtos;

// entrada de put api/ordenes/{id}/estado
public class CambiarEstadoDto
{
    [Required(ErrorMessage = "El estado es requerido.")]
    [EnumDataType(typeof(EstadoOrden), ErrorMessage = "El estado no es válido.")]
    public EstadoOrden Estado { get; set; }
}
