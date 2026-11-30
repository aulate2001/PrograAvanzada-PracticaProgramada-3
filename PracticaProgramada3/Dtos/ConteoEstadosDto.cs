namespace PracticaProgramada3.Dtos;

// contadores de la pantalla de consulta
public class ConteoEstadosDto
{
    public int Pendiente { get; set; }
    public int EnReparacion { get; set; }
    public int Reparado { get; set; }
    public int Entregado { get; set; }
    public int Total => Pendiente + EnReparacion + Reparado + Entregado;
}
