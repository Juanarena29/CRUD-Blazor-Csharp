using System.ComponentModel.DataAnnotations;
using CE.Aplicacion.Entidades;

namespace CE.UI.Models;

public class ReservaModificacionModel
{
    public int Id { get; set; }

    // PersonaId se mantiene pero no se permite modificar
    public int PersonaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID del evento es requerido")]
    public int EventoDeportivoId { get; set; }

    public DateTime FechaAltaReserva { get; set; }

    [Required(ErrorMessage = "El estado es requerido")]
    public EstadoAsistencia Estado { get; set; }
}
