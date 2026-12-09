
/// <summary>
/// Representa un nodo que almacena una dirección web
/// y referencia al siguiente nodo.
/// </summary>
public class Nodo
{
    public string Dato { get; set; }
    public Nodo? Siguiente { get; set; }

    public Nodo(string dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}
