using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;

namespace CE.Aplicacion.UseCases;

public class ListarEventosUseCase(IRepositorioEvento repositorio)
{
    public List <EventoDeportivo> Ejecutar() => repositorio.ListarEventos();
}
