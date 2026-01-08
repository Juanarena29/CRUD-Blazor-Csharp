using System.Data.Common;

namespace CE.Aplicacion.Entidades;

public class Usuario
{   
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;  // ← CAMBIO 1
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public ICollection<UsuarioPermiso> UsuarioPermisos { get; set; } = new List<UsuarioPermiso>();
    public IEnumerable<Permiso> Permisos => UsuarioPermisos.Select(up => up.Permiso);
    public Usuario(string nom, string ape, string em)
    {
        Nombre = nom;
        Apellido = ape;
        Email = em;
    }

    public Usuario() { }

    public override String ToString()
    {
        return $"Nombre: {Nombre}, Apellido: {Apellido}, Email: {Email}";
    }

}