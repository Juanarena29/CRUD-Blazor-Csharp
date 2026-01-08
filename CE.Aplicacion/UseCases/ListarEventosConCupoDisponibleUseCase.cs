using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;

namespace CE.Aplicacion.UseCases;

public class ListarEventosConCupoDisponibleUseCase(IRepositorioEvento repoEventos, IRepositorioReserva repoReserva)
{
    public List<EventoDeportivo> Ejecutar()
    {
        var eventosFiltrados = new List<EventoDeportivo>();
        var listaeventos = repoEventos.ListarEventos();

        foreach (EventoDeportivo evento in listaeventos)
        {
            if (evento.FechaHoraInicio >= DateTime.Now)
            {
                int reservasevento = repoReserva.CantidadReservasEvento(evento.Id);

                if (evento.CupoMaximo > reservasevento)
                {
                    eventosFiltrados.Add(evento);
                }
            }
        }

        return eventosFiltrados;
    }
}
