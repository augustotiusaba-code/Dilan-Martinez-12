
/// <summary>
/// Implementa una pila usando nodos enlazados.
/// Sigue el principio LIFO: el último en entrar es el primero en salir.
/// </summary>
public class Pila
{
    private Nodo? cima;
    private int cantidad;

    public Pila()
    {
        cima = null;
        cantidad = 0;
    }

    public bool IsEmpty()
    {
        return cima == null;
    }

    public int Count()
    {
        return cantidad;
    }

    public void Push(string dato)
    {
        Nodo nuevo = new Nodo(dato);
        nuevo.Siguiente = cima;
        cima = nuevo;
        cantidad++;
    }

    public string? Pop()
    {
        if (IsEmpty())
            return null;

        string dato = cima!.Dato;
        cima = cima.Siguiente;
        cantidad--;

        return dato;
    }

    public string? Peek()
    {
        return cima?.Dato;
    }

    public void Mostrar()
    {
        if (IsEmpty())
        {
            Console.WriteLine("Historial vacío.");
            return;
        }

        Nodo? actual = cima;

        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente;
        }
    }

    public void Clear()
    {
        cima = null;
        cantidad = 0;
    }
}
