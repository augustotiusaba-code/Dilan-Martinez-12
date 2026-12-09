
/// <summary>
/// Gestiona la navegación mediante dos pilas:
/// atrás y adelante.
/// </summary>
public class Navegador
{
    private string paginaActual = "google.com";

    private readonly Pila pilaAtras = new Pila();
    private readonly Pila pilaAdelante = new Pila();

    public void VisitarPagina(string direccion)
    {
        if (string.IsNullOrWhiteSpace(direccion))
        {
            Console.WriteLine("La dirección no puede estar vacía.");
            return;
        }

        pilaAtras.Push(paginaActual);
        paginaActual = direccion.Trim();
        pilaAdelante.Clear();

        Console.WriteLine("Visitando: " + paginaActual);
    }

    public void Retroceder()
    {
        if (pilaAtras.IsEmpty())
        {
            Console.WriteLine("No hay páginas anteriores.");
            return;
        }

        pilaAdelante.Push(paginaActual);
        paginaActual = pilaAtras.Pop()!;

        MostrarPaginaActual();
    }

    public void Avanzar()
    {
        if (pilaAdelante.IsEmpty())
        {
            Console.WriteLine("No hay páginas siguientes.");
            return;
        }

        pilaAtras.Push(paginaActual);
        paginaActual = pilaAdelante.Pop()!;

        MostrarPaginaActual();
    }

    public void MostrarPaginaActual()
    {
        Console.WriteLine("Página actual: " + paginaActual);
    }

    public void MostrarHistorialAtras()
    {
        Console.WriteLine("Historial hacia atrás:");
        pilaAtras.Mostrar();
    }

    public void MostrarHistorialAdelante()
    {
        Console.WriteLine("Historial hacia adelante:");
        pilaAdelante.Mostrar();
    }

    public void ContarPaginas()
    {
        Console.WriteLine("Páginas atrás: " + pilaAtras.Count());
        Console.WriteLine("Páginas adelante: " + pilaAdelante.Count());
        Console.WriteLine("Total en historial: " +
            (pilaAtras.Count() + pilaAdelante.Count()));
    }

    public void LimpiarHistorial()
    {
        pilaAtras.Clear();
        pilaAdelante.Clear();

        Console.WriteLine("Historial limpiado.");
    }
}
