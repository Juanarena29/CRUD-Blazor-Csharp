using System;

namespace CE.Aplicacion.Excepciones;

public class ContrasenaIncorrectaException : Exception
{
    public ContrasenaIncorrectaException(string mensaje): base(mensaje) {}

}
