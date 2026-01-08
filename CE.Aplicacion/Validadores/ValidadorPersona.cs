using CE.Aplicacion.Entidades;
using System.Text;

namespace CE.Aplicacion.Validadores;

public class ValidadorPersona()
{

    public bool Validar(Persona p, out string mensajeError)
    {
        // Refactor: unificación de acumulación de mensajes de validación
        var sb = new StringBuilder();

        if (string.IsNullOrEmpty(p.DNI))
        {
            sb.Append("El dni no puede estar vacío. \n");
        }
        if (string.IsNullOrEmpty(p.Nombre))
        {
            sb.Append("El nombre no puede estar vacío. \n");
        }
        if (string.IsNullOrEmpty(p.Apellido))
        {
            sb.Append("El apellido no puede estar vacío. \n");
        }
        if (string.IsNullOrEmpty(p.Email))
        {
            sb.Append("El email no puede estar vacío. \n");
        }
        mensajeError = sb.ToString();
        return sb.Length == 0;
    }
}