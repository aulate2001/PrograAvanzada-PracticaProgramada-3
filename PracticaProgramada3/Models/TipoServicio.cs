using System.ComponentModel.DataAnnotations;

namespace PracticaProgramada3.Models;

public class TipoServicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es requerido.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Orden> Ordenes { get; set; } = new List<Orden>();
}
