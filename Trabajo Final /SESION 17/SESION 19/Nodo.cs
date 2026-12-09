/// <summary>Nodo de la cola: guarda un trabajo y el enlace al siguiente nodo.</summary>
public class Nodo
{
    public TrabajoImpresion Dato { get; }
    public Nodo? Siguiente { get; set; } // null en el último nodo.

    public Nodo(TrabajoImpresion dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}
