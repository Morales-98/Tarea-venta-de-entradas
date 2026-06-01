using System;

class Program
{
    static void Main()
    {
        string continuar = "S";

        // Acumulador para el número de factura
        int numeroFactura = 1;

        // Acumuladores y contadores para cada localidad
        int cantSol = 0;
        int cantSombra = 0;
        int cantPreferencial = 0;

        double acumSol = 0;
        double acumSombra = 0;
        double acumPreferencial = 0;

        while (continuar.ToUpper() == "S")
        {
            Console.WriteLine("Bienvenido al sistema de venta de entradas de la seleccion de Costa Rica");

            // Se asigna automáticamente la factura
            string factura = numeroFactura.ToString();

            Console.WriteLine($"Numero de factura: {factura}");

            Console.WriteLine("Favor de ingresar su numero de cedula: ");
            string cedula = Console.ReadLine();

            Console.WriteLine("Favor de ingresar su nombre completo: ");
            string nombre = Console.ReadLine();

            int localidad;

            // Validacion de localidad
            do
            {
                Console.WriteLine("Favor de ingresar la localidad a la que desea asistir: ");
                Console.WriteLine("1. Sol Norte/Sur");
                Console.WriteLine("2. Sombra Este/Oeste");
                Console.WriteLine("3. Preferencial");

                localidad = int.Parse(Console.ReadLine());

                if (localidad < 1 || localidad > 3)
                {
                    Console.WriteLine("Localidad no valida, por favor ingrese una opcion valida.");
                }

            } while (localidad < 1 || localidad > 3);

            int cantidad;

            // Validacion de cantidad maxima de entradas
            do
            {
                Console.WriteLine("Favor ingresar la cantidad de entradas que desea comprar (Maximo 4): ");
                cantidad = int.Parse(Console.ReadLine());

                if (cantidad < 1 || cantidad > 4)
                {
                    Console.WriteLine("Error: Solo puede comprar de 1 a 4 entradas.");
                }

            } while (cantidad < 1 || cantidad > 4);

            string nombreLocalidad = "";
            double precio = 0;

            // Calcular precio según localidad
            if (localidad == 1)
            {
                nombreLocalidad = "Sol Norte/Sur";
                precio = 10500;
                cantSol += cantidad;
            }
            else if (localidad == 2)
            {
                nombreLocalidad = "Sombra Este/Oeste";
                precio = 20500;
                cantSombra += cantidad;
            }
            else
            {
                nombreLocalidad = "Preferencial";
                precio = 25500;
                cantPreferencial += cantidad;
            }

            // Calculos
            double subtotal = precio * cantidad;
            double cargoServicio = cantidad * 1000;
            double totalPagarConCargo = subtotal + cargoServicio;

            // Acumuladores
            if (localidad == 1)
            {
                acumSol += subtotal;
            }
            else if (localidad == 2)
            {
                acumSombra += subtotal;
            }
            else
            {
                acumPreferencial += subtotal;
            }

            // Resumen de factura
            Console.WriteLine("\n----- Resumen de la factura -----");
            Console.WriteLine($"Numero de factura: {factura}");
            Console.WriteLine($"Cedula: {cedula}");
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Localidad: {nombreLocalidad}");
            Console.WriteLine($"Cantidad de entradas: {cantidad}");
            Console.WriteLine($"Subtotal: {subtotal}");
            Console.WriteLine($"Cargo por servicio: {cargoServicio}");
            Console.WriteLine($"Total a pagar: {totalPagarConCargo}");

            // Aumenta el número de factura
            numeroFactura++;

            Console.WriteLine("\n¿Desea realizar otra compra? (S/N)");
            continuar = Console.ReadLine();
            Console.WriteLine();
        }

        // Estadisticas finales
        Console.WriteLine("----Estadisticas de ventas----");

        Console.WriteLine($"\nCantidad Entradas Localidad Sol Norte/Sur: {cantSol}");
        Console.WriteLine($"Acumulado Dinero Localidad Sol Norte/Sur: {acumSol}");

        Console.WriteLine($"\nCantidad Entradas Localidad Sombra Este/Oeste: {cantSombra}");
        Console.WriteLine($"Acumulado Dinero Localidad Sombra Este/Oeste: {acumSombra}");

        Console.WriteLine($"\nCantidad Entradas Localidad Preferencial: {cantPreferencial}");
        Console.WriteLine($"Acumulado Dinero Localidad Preferencial: {acumPreferencial}");

        Console.WriteLine("\nGracias por su compra, ¡Pura Vida!");
        Console.WriteLine("\nFin del programa.");
    }
}