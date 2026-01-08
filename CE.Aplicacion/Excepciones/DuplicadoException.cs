using System;

namespace CE.Aplicacion.Excepciones;

public class DuplicadoException : Exception
{
    public DuplicadoException(string mensaje) : base(mensaje) {}
}
