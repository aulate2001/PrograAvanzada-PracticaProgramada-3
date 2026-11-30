namespace PracticaProgramada3.Models;

// los valores numericos se guardan en la bd, no cambiarlos
public enum EstadoOrden
{
    Pendiente = 1,
    EnReparacion = 2,
    Reparado = 3,
    Entregado = 4
}

public static class EstadoOrdenExtensions
{
    // texto para mostrar en pantalla
    public static string ATexto(this EstadoOrden estado) => estado switch
    {
        EstadoOrden.Pendiente => "Pendiente",
        EstadoOrden.EnReparacion => "En reparación",
        EstadoOrden.Reparado => "Reparado",
        EstadoOrden.Entregado => "Entregado",
        _ => estado.ToString()
    };
}
