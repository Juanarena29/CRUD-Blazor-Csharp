using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;

namespace CE.Aplicacion.UseCases;

public class ListarResponsablesUseCase(IRepositorioPersona _repoPersona)
{
    public List<Persona> Ejecutar()
    {
        return _repoPersona.ListarResponsables();
    }
}
