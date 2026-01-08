using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;

namespace CE.Aplicacion.UseCases;

public class ListarPersonaUseCase(IRepositorioPersona repositorio)
{
    public List<Persona> Ejecutar() => repositorio.ListarPersonas();
}
