using System;
using System.ComponentModel.DataAnnotations;
using CE.Aplicacion.Entidades;
namespace CE.UI.Models;

public class ReservaAltaModel
{
    [Range(1, int.MaxValue, ErrorMessage = "El ID de la persona es obligatorio.")]
    public int PersonaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El ID del evento es obligatorio.")]
    public int EventoDeportivoId { get; set; }

    [Required]
    public EstadoAsistencia Estado { get; set; } = EstadoAsistencia.Pendiente;
}
