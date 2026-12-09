Navegador navegador = new Navegador();

int opcion;

do
{
    Console.WriteLine("\n===== NAVEGADOR INTELIGENTE =====");
    Console.WriteLine("1. Visitar página");
    Console.WriteLine("2. Retroceder");
    Console.WriteLine("3. Avanzar");
    Console.WriteLine("4. Mostrar página actual");
    Console.WriteLine("5. Mostrar historial atrás");
    Console.WriteLine("6. Mostrar historial adelante");
    Console.WriteLine("7. Contar páginas");
    Console.WriteLine("8. Limpiar historial");
    Console.WriteLine("9. Salir");
    Console.Write("Seleccione una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        Console.WriteLine("Ingrese una opción válida.");
        continue;
    }

    switch (opcion)
    {
        case 1:
            Console.Write("Ingrese la dirección web: ");
            string direccion = Console.ReadLine() ?? "";
            navegador.VisitarPagina(direccion);
            break;

        case 2:
            navegador.Retroceder();
            break;

        case 3:
            navegador.Avanzar();
            break;

        case 4:
            navegador.MostrarPaginaActual();
            break;

        case 5:
            navegador.MostrarHistorialAtras();
            break;

        case 6:
            navegador.MostrarHistorialAdelante();
            break;

        case 7:
            navegador.ContarPaginas();
            break;

        case 8:
            navegador.LimpiarHistorial();
            break;

        case 9:
            Console.WriteLine("Cerrando navegador...");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

} while (opcion != 9);

