using CE.Aplicacion.Entidades;
using CE.Aplicacion.Excepciones;
using CE.Aplicacion.Interfaces;
using System.Linq;

namespace CE.Repositorios;

public class ServicioAutorizacion : IServicioAutorizacion
{
    public bool PoseeElPermiso(int id, Permiso permiso)
    {
        using (var _context = new RepositorioContext())
        {
            return _context.UsuarioPermisos
                .Any(up => up.UsuarioId == id && up.Permiso == permiso);
        }
    }

    public void DarPermiso(int idEmisor, int idReceptor, Permiso permiso)
    {
        using (var _context = new RepositorioContext())
        {
            var emisor = _context.Usuarios.Find(idEmisor);
            var receptor = _context.Usuarios.Find(idReceptor);

            if (emisor == null || receptor == null)
                throw new EntidadNotFoundException("Emisor o receptor no existe.");

            // Solo puede dar permisos si es admin o tiene DarPermiso
            bool puedeDarPermiso = idEmisor == 1 || PoseeElPermiso(idEmisor, Permiso.DarPermiso);

            if (puedeDarPermiso)
            {
                bool yaTienePermiso = _context.UsuarioPermisos
                    .Any(up => up.UsuarioId == idReceptor && up.Permiso == permiso);

                if (!yaTienePermiso)
                {
                    _context.UsuarioPermisos.Add(new UsuarioPermiso
                    {
                        UsuarioId = idReceptor,
                        Permiso = permiso
                    });
                    _context.SaveChanges();
                }
            }
            else
            {
                throw new FalloAutorizacionException("No tienes permisos para esta acción");
            }
        }
    }
}