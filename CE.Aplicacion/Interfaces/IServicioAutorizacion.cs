using CE.Aplicacion.Entidades;

namespace CE.Aplicacion.Interfaces;

public interface IServicioAutorizacion
{
    bool PoseeElPermiso(int IdUsuario, Permiso permiso);

    void DarPermiso(int idEmisor, int idReceptor, Permiso permiso);

}
