using System;

/// <summary>Menú principal y validación de entradas.</summary>
class Program
{
    static void Main()
    {
        GestorImpresion gestor = new GestorImpresion();
        string opcion;

        do
        {
            MostrarMenu();
            Console.Write("Opción: ");
            opcion = Console.ReadLine()?.Trim() ?? "0";

            switch (opcion)
            {
                case "1":
                {
                    string? usuario = LeerTexto("Usuario: ");
                    if (usuario == null) return;
                    string? documento = LeerTexto("Documento: ");
                    if (documento == null) return;
                    int? paginas = LeerPaginas("Número de páginas: ");
                    if (paginas == null) return;

                    gestor.RegistrarTrabajo(usuario, documento, paginas.Value);
                    break;
                }
                case "2": gestor.ImprimirSiguiente(); break;
                case "3": gestor.ConsultarProximo(); break;
                case "4": gestor.MostrarPendientes(); break;
                case "5": gestor.ContarPendientes(); break;
                case "6": gestor.TotalPaginasPendientes(); break;
                case "7": gestor.MostrarEstadisticas(); break;
                case "8": gestor.CancelarPendientes(); break;
                case "0": Console.WriteLine("Hasta pronto."); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != "0");
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n=== CENTRO DE IMPRESIÓN INTELIGENTE ===");
        Console.WriteLine("1. Registrar trabajo");
        Console.WriteLine("2. Imprimir siguiente");
        Console.WriteLine("3. Consultar próximo trabajo");
        Console.WriteLine("4. Mostrar pendientes");
        Console.WriteLine("5. Contar pendientes");
        Console.WriteLine("6. Total de páginas pendientes");
        Console.WriteLine("7. Mostrar estadísticas");
        Console.WriteLine("8. Cancelar pendientes");
        Console.WriteLine("0. Salir");
    }

    /// <summary>Pide un texto no vacío; null indica fin de la entrada (Ctrl + Z).</summary>
    static string? LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto == null) return null;
            if (!string.IsNullOrWhiteSpace(texto))
                return texto.Trim();
            Console.WriteLine("El campo es obligatorio.");
        }
    }

    /// <summary>Pide un entero mayor que cero; null indica fin de la entrada (Ctrl + Z).</summary>
    static int? LeerPaginas(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto == null) return null;
            if (int.TryParse(texto, out int paginas) && paginas > 0)
                return paginas;
            Console.WriteLine("Ingrese un número entero mayor que cero.");
        }
    }
}
