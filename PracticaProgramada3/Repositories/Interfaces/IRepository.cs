namespace PracticaProgramada3.Repositories.Interfaces;

// operaciones basicas de acceso a datos
public interface IRepository<T> where T : class
{
    Task<T?> ObtenerPorIdAsync(int id);
    Task<List<T>> ObtenerTodosAsync();
    Task AgregarAsync(T entidad);
    void Actualizar(T entidad);
    void Eliminar(T entidad);

    // persiste los cambios pendientes
    Task GuardarAsync();
}
