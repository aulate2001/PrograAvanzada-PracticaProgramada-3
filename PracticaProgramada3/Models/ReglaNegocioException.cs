namespace PracticaProgramada3.Models;

// error de negocio con el codigo http que debe devolver la api
public class ReglaNegocioException(int estado, string mensaje) : Exception(mensaje)
{
    public int Estado { get; } = estado;

    // 400 datos invalidos
    public static ReglaNegocioException Invalida(string mensaje) => new(StatusCodes.Status400BadRequest, mensaje);

    // 404 recurso inexistente
    public static ReglaNegocioException NoEncontrada(string mensaje) => new(StatusCodes.Status404NotFound, mensaje);

    // 409 operacion incompatible con el estado actual
    public static ReglaNegocioException Conflicto(string mensaje) => new(StatusCodes.Status409Conflict, mensaje);
}
