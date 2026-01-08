using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;
using CE.Aplicacion.Excepciones;
using CE.Aplicacion.Validadores;

namespace CE.Aplicacion.UseCases;

public class PersonaModificacionUseCase(IRepositorioPersona repositorio, ValidadorPersona validador, IServicioAutorizacion autorizacion)
{
    public void Ejecutar(Persona persona, int idUsuario)
    {
        // Permitir que una persona se modifique a sí misma aunque no tenga el permiso
        bool esMismaPersona = persona.Id == idUsuario;

        if (!esMismaPersona && !autorizacion.PoseeElPermiso(idUsuario, Permiso.PersonaModificacion)){
            throw new FalloAutorizacionException("No posee el permiso para realizar esta acción \n");
        }

        if (!validador.Validar(persona, out string mensajeError))
        {
            throw new ValidacionException(mensajeError);
        }

        if (!repositorio.ExistePersona(persona.Id)){
            throw new EntidadNotFoundException("No se ha encontrado la persona. \n");
        }
    
        repositorio.Modificar(persona);
    }
}