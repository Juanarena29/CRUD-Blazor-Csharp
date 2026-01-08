using CE.Aplicacion.Entidades;
namespace CE.Aplicacion.Interfaces;

public interface IRepositorioPersona
{

    void AgregarPersona(Persona persona);
    Persona? ObtenerPorId(int id);
    List<Persona> ListarPersonas();
    void Modificar(Persona persona);
    void Eliminar(int id);
    
    bool DniRepetido(string dni);
    bool EmailRepetido(string mail); 
    bool ExistePersona(int id);
    List<Persona> ListarResponsables();

}
