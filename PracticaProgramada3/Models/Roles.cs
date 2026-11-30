namespace PracticaProgramada3.Models;

// nombres de roles para usar en [Authorize(Roles = ...)]
public static class Roles
{
    public const string Admin = "Admin";
    public const string Tecnico = "Tecnico";
    public const string AdminOTecnico = Admin + "," + Tecnico;
}
