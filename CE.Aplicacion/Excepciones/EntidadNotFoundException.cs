using System;

namespace CE.Aplicacion.Excepciones;

public class EntidadNotFoundException: Exception
{
    public EntidadNotFoundException(string mensaje) :base(mensaje) {}
}
