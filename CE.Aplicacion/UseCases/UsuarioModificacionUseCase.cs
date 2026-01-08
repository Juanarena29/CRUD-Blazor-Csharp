using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;
using CE.Aplicacion.Excepciones;

namespace CE.Aplicacion.UseCases;

public class UsuarioModificacionUseCase(IRepositorioUsuario repou, IServicioAutorizacion servicio)
{
    public void Ejecutar(int id, int idModificar, Usuario u)
    {
        // 1. Verificación de existencia de usuario
        if (!repou.ExisteUsuario(id) || (!repou.ExisteUsuario(idModificar)))
        {
            throw new EntidadNotFoundException("No existe usuario");
        }

        // 2. Permitir SIEMPRE si modifica a sí mismo, exigir permiso solo si modifica a otro
        if (id != idModificar && !servicio.PoseeElPermiso(id, Permiso.UsuarioModificacion))
        {
            throw new FalloAutorizacionException("No tiene permiso para modificar otros usuarios.");
        }

        repou.ModificarUsuario(idModificar, u); 
    }
}