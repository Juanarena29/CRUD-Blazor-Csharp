using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;
using System.Text;

namespace CE.Aplicacion.Validadores;

public class ValidadorEventos(IRepositorioPersona repoper)
{
    public bool Validar(EventoDeportivo evento, out string mensajeError)
    {
        // Refactor: unificación de acumulación de mensajes de validación
        var sb = new StringBuilder();

        if (string.IsNullOrWhiteSpace(evento.Nombre))
        {
            sb.Append("Nombre inválido. \n");
        }
        if (string.IsNullOrWhiteSpace(evento.Descripcion))
        {
            sb.Append("Descripción inválida. \n");
        }
        if (!int.IsPositive(evento.CupoMaximo))
        {
            sb.Append("El cupo debe ser mayor a 0. \n");
        }
        if (!double.IsPositive(evento.DuracionHoras))
        {
            sb.Append("La duración del evento debe ser mayor a 0. \n");
        }
        if (DateTime.Compare(evento.FechaHoraInicio, DateTime.Now) < 0)
        {
            sb.Append("La fecha debe ser posterior o igual a la fecha actual. \n");
        }
        if (!repoper.ExistePersona(evento.ResponsableId))
        {
            sb.Append("ID de Responsable inválido \n");
        }
        mensajeError = sb.ToString();
        return sb.Length == 0;
    }

}
