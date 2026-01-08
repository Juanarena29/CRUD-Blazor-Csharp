using CE.Aplicacion.UseCases;
using CE.Aplicacion.Entidades;
using CE.Aplicacion.Excepciones;


public class SesionUsuario(IniciarSesionUseCase login)
{
    public Usuario? Usuario { get; private set; }
    public event Action? OnChange;
    public bool EstaLogueado => Usuario != null;

    public void IniciarSesion(String email, String contrasenia)
    {
        Console.WriteLine($"=== INICIO SESION DEBUG ===");
        Console.WriteLine($"Email recibido: '{email}'");
        Console.WriteLine($"Contraseña recibida: '{contrasenia}' (longitud: {contrasenia?.Length})");

        try
        {
            if (contrasenia is null)
            {
                throw new ContrasenaIncorrectaException("Datos incorrectos. Verificá tu correo y contraseña.");
            }

            Console.WriteLine("Llamando a login.Ejecutar...");
            Usuario = login.Ejecutar(email, contrasenia);

            if (Usuario != null)
            {
                Console.WriteLine($"✅ Usuario obtenido exitosamente:");
                Console.WriteLine($"   - ID: {Usuario.Id}");
                Console.WriteLine($"   - Nombre: {Usuario.Nombre}");
                Console.WriteLine($"   - Email: {Usuario.Email}");
                Console.WriteLine($"   - EstaLogueado: {EstaLogueado}");
            }
            else
            {
                Console.WriteLine("❌ Usuario es null después del UseCase");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ EXCEPCIÓN en IniciarSesion:");
            Console.WriteLine($"   - Tipo: {ex.GetType().Name}");
            Console.WriteLine($"   - Mensaje: {ex.Message}");
            Console.WriteLine($"   - StackTrace: {ex.StackTrace}");
            throw; // Re-lanzar para que se capture en el componente
        }

        Console.WriteLine("Disparando OnChange...");
        OnChange?.Invoke();
        Console.WriteLine($"=== FIN SESION DEBUG - EstaLogueado: {EstaLogueado} ===");
    }

    public void CerrarSesion()
    {
        Console.WriteLine("SesionUsuario.CerrarSesion llamado");
        Usuario = null;
        OnChange?.Invoke();
    }

    // Resto de métodos...
    public void ActualizarUsuario(Usuario usuarioActualizado)
    {
        if (Usuario != null && usuarioActualizado != null)
        {
            Usuario = usuarioActualizado;
            OnChange?.Invoke();
        }
    }

    public string Email => Usuario?.Email ?? "";
}