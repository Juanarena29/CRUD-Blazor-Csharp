using CE.Aplicacion.Entidades;
using System.Text;

namespace CE.Aplicacion.Validadores;

public class ValidadorUsuario()
{
    public bool Validar(Usuario u, out string MensajeError)
    {
        // Refactor: unificación de acumulación de mensajes de validación
        var sb = new StringBuilder();

        if (string.IsNullOrEmpty(u.Nombre))
        {
            sb.Append("El nombre no puede estar vacío. \n");
        }
        if (string.IsNullOrEmpty(u.Apellido))
        {
            sb.Append("El apellido no puede estar vacío. \n");
        }

        MensajeError = sb.ToString();
        return sb.Length == 0;
    }
}
