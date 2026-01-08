using CE.Aplicacion.Interfaces;
using CE.Aplicacion.Entidades;
using CE.Aplicacion.Excepciones;

namespace CE.Aplicacion.UseCases;

public class IniciarSesionUseCase
{
    private readonly IRepositorioUsuario _repoUsuarios;
    private readonly IHashService _servicioHash;

    public IniciarSesionUseCase(IRepositorioUsuario repoUsuarios, IHashService servicioHash)
    {
        _repoUsuarios = repoUsuarios;
        _servicioHash = servicioHash;
    }

    public Usuario Ejecutar(String correo, string contrasena)
    {
        if (contrasena is null)
        {
            throw new ContrasenaIncorrectaException("Contraseña incorrecta.");
        }

        Console.WriteLine($"=== UseCase DEBUG ===");
        Console.WriteLine($"Correo recibido: '{correo}'");
        Console.WriteLine($"Contraseña recibida: '{contrasena}' (longitud: {contrasena?.Length})");

        var usuario = _repoUsuarios.ObtenerPorCorreo(correo);

        if (usuario == null)
        {
            Console.WriteLine("Usuario no encontrado en BD");
            throw new CorreoIncorrectoException("Correo no encontrado.");
        }

        Console.WriteLine($"Usuario encontrado: {usuario.Nombre} ({usuario.Email})");
        Console.WriteLine($"Hash en BD: {usuario.PasswordHash}");

        var hash = _servicioHash.Hash(contrasena!);
        Console.WriteLine($"Hash calculado: {hash}");
        Console.WriteLine($"¿Coinciden?: {usuario.PasswordHash == hash}");

        if (usuario.PasswordHash != hash)
        {
            Console.WriteLine("Contraseña incorrecta");
            throw new ContrasenaIncorrectaException("Contraseña incorrecta.");
        }

        Console.WriteLine("✅ Login exitoso, retornando usuario");
        return usuario;
    }
}
