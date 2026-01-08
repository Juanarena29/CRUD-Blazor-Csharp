using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;
using System.Text;

namespace CE.Aplicacion.Validadores;

public class ValidadorReserva(IRepositorioPersona repoper, IRepositorioEvento repoeve, IRepositorioReserva repores)
{

    public bool Validar(Persona persona, EventoDeportivo evento, out string mensajeError)
    {
        // Refactor: unificación de acumulación de mensajes de validación
        var sb = new StringBuilder();

        if (!repoper.ExistePersona(persona.Id))
        {
            sb.Append("El ID de persona no existe. \n");
        }
        if (!repoeve.ExisteEvento(evento.Id))
        {
            sb.Append("No se encuentran eventos con ese ID. \n");
        }
        if (repores.ReservaExistente(persona.Id, evento.Id))
        {
            sb.Append("Esta persona ya ha reservado para este evento. \n");
        }
        if (repores.CantidadReservasEvento(evento.Id) == evento.CupoMaximo)
        {
            sb.Append("No hay cupo disponible para este evento. \n");
        }
        mensajeError = sb.ToString();
        return sb.Length == 0;
    }
}