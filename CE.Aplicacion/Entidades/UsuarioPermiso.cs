namespace CE.Aplicacion.Entidades;

public class UsuarioPermiso
{
    public int UsuarioId { get; set; }    
    public Usuario? Usuario { get; set; }   

    public Permiso Permiso { get; set; }   
}