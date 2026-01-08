using System;

namespace CE.Aplicacion.Excepciones;

public class FalloAutorizacionException : Exception
{
    public FalloAutorizacionException(string mensaje)  :base(mensaje) {}
}
