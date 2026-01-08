using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;

namespace CE.Aplicacion.UseCases;

public class ListarReservasUseCase(IRepositorioReserva repositorio)
{
    public List<Reserva> Ejecutar() => repositorio.ListarReservas();
}
