using System;

namespace CE.Aplicacion.Excepciones;

public class CorreoIncorrectoException : Exception
{
    public CorreoIncorrectoException(string mensaje): base(mensaje) {}

}
