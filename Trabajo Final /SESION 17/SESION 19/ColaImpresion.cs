using System;

/// <summary>
/// Cola dinámica FIFO de trabajos de impresión, hecha con nodos enlazados.
/// Invariantes: cola vacía => frente == null, final == null y cantidad == 0;
/// un solo nodo => frente y final referencian el mismo nodo;
/// el nodo final siempre tiene Siguiente == null.
/// </summary>
public class ColaImpresion
{
    private Nodo? frente;  // Primer nodo: el próximo en imprimirse.
    private Nodo? final;   // Último nodo: donde se inserta.
    private int cantidad;  // Trabajos pendientes.

    public ColaImpresion()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }

    /// <summary>Indica si la cola está vacía.</summary>
    public bool IsEmpty()
    {
        return frente == null;
    }

    /// <summary>Devuelve el número de trabajos pendientes, O(1).</summary>
    public int Count()
    {
        return cantidad;
    }

    /// <summary>Inserta un trabajo al final de la cola, O(1).</summary>
    public void Enqueue(TrabajoImpresion trabajo)
    {
        Nodo nuevo = new Nodo(trabajo);

        if (final == null)
            frente = nuevo;           // Cola vacía: el nuevo nodo es también el primero.
        else
            final.Siguiente = nuevo;  // Enlazar el último nodo con el nuevo.

        final = nuevo;
        cantidad++;
    }

    /// <summary>Retira y devuelve el primer trabajo, O(1); null si la cola está vacía.</summary>
    public TrabajoImpresion? Dequeue()
    {
        if (frente == null)
            return null;

        TrabajoImpresion dato = frente.Dato;
        frente = frente.Siguiente;
        cantidad--;

        // Si se retiró el último nodo, final debe quedar en null:
        // de lo contrario apuntaría a un nodo que ya no pertenece a la cola.
        if (frente == null)
            final = null;

        return dato;
    }

    /// <summary>Devuelve el primer trabajo sin retirarlo, O(1); null si la cola está vacía.</summary>
    public TrabajoImpresion? Peek()
    {
        return frente?.Dato;
    }

    /// <summary>Muestra los trabajos pendientes en orden de llegada, O(n).</summary>
    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("No hay trabajos pendientes.");
            return;
        }

        Nodo? actual = frente;
        int posicion = 1;
        while (actual != null)
        {
            Console.WriteLine($"{posicion}. {actual.Dato}");
            actual = actual.Siguiente;
            posicion++;
        }
    }

    /// <summary>Suma las páginas de los trabajos en cola, O(n).</summary>
    public int TotalPaginas()
    {
        int total = 0;
        Nodo? actual = frente; // Referencia auxiliar: frente y final no se modifican.
        while (actual != null)
        {
            total += actual.Dato.Paginas;
            actual = actual.Siguiente;
        }
        return total;
    }

    /// <summary>Vacía la cola desvinculando todos los nodos, O(1).</summary>
    public void Clear()
    {
        frente = null;
        final = null;
        cantidad = 0;
    }
}
