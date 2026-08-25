using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Registro_de_Ventas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Esta lista almacena los nombres de los vendedores.
            List<string> vendedores = new List<string>();

            // Esta lista almacena el monto de cada venta válida.
            List<double> ventas = new List<double>();


            // Guarda la suma de todas las ventas registradas.
            double sumaVentas = 0;

            // Guardarán la venta más alta y la venta más baja.
            double ventaMayor = 0;
            double ventaMenor = 0;

            // Se solicita al usuario cuántas ventas desea registrar.
            Console.Write("¿Cuántas ventas desea registrar?: ");
            int cantidadVentas = int.Parse(Console.ReadLine());


            // El ciclo for se repite dependiendo de la cantidad
            // de ventas que el usuario indicó anteriormente.
            for (int i = 0; i < cantidadVentas; i++)
            {
                Console.WriteLine("\nVenta #" + (i + 1));

                // Se solicita el nombre del vendedor.
                Console.Write("Nombre del vendedor: ");
                string nombre = Console.ReadLine();

                // Se solicita el monto de la venta.
                Console.Write("Monto de la venta: $");
                double monto = double.Parse(Console.ReadLine());

                // Si el monto ingresado es negativo, el registro
                // se ignora y continue pasa a la siguiente repetición
                // del ciclo.
                if (monto < 0)
                {
                    Console.WriteLine(
                        "Monto negativo. El registro será ignorado."
                    );

                    continue;
                }

                // Si el usuario captura un monto igual a 0,
                // break termina completamente el ciclo y ya no
                // se solicitan más ventas.
                if (monto == 0)
                {
                    Console.WriteLine(
                        "Se ingresó 0. Captura finalizada."
                    );

                    break;
                }

                // Si la venta es válida, se guarda el nombre del
                // vendedor y el monto en sus respectivas listas.
                vendedores.Add(nombre);
                ventas.Add(monto);

                // Se suma el monto actual al acumulado de ventas.
                sumaVentas += monto;

                // Si la venta es menor a $1,000 se considera Venta Baja.
                if (monto < 1000)
                {
                    Console.WriteLine("Clasificación: Venta Baja");
                }

                // Si está entre $1,000 y $4,999 se considera Venta Media.
                else if (monto < 5000)
                {
                    Console.WriteLine("Clasificación: Venta Media");
                }

                // Si es igual o mayor a $5,000 se considera Venta Alta.
                else
                {
                    Console.WriteLine("Clasificación: Venta Alta");
                }

                // Si es la primera venta registrada, se utiliza
                // como valor inicial para la venta mayor y menor.
                if (ventas.Count == 1)
                {
                    ventaMayor = monto;
                    ventaMenor = monto;
                }
                else
                {
                    // Comparamos el monto actual con la venta mayor.
                    if (monto > ventaMayor)
                    {
                        ventaMayor = monto;
                    }

                    // Comparamos el monto actual con la venta menor.
                    if (monto < ventaMenor)
                    {
                        ventaMenor = monto;
                    }
                }
            }
            Console.WriteLine("Vendedores registrados");
            // foreach recorre todos los elementos almacenados
            // dentro de la lista de vendedores.
            foreach (string vendedor in vendedores)
            {
                Console.WriteLine(vendedor);
            }


            // Estadistica de ventas 
            Console.WriteLine("Estadísticas");

            // Antes de calcular las estadísticas se verifica que
            // exista por lo menos una venta válida.
            // Esto también evita dividir entre cero al sacar el promedio.
            if (ventas.Count > 0)
            {
                // El promedio se obtiene dividiendo la suma de las
                // ventas entre la cantidad de ventas registradas.
                double promedio = sumaVentas / ventas.Count;

                // Se muestran los resultados.
                Console.WriteLine(
                    "Total de ventas registradas: " + ventas.Count
                );

                Console.WriteLine(
                    "Suma acumulada: $" + sumaVentas
                );

                Console.WriteLine(
                    "Promedio de ventas: $" + promedio
                );

                Console.WriteLine(
                    "Venta más alta: $" + ventaMayor
                );

                Console.WriteLine(
                    "Venta más baja: $" + ventaMenor
                );
            }
            else
            {
                // Este mensaje aparece si no se registró ninguna
                // venta válida.
                Console.WriteLine("No se registraron ventas.");
            }
            // Fin del programa
            // Evita que la consola se cierre inmediatamente.
            Console.WriteLine("Picale lo que sea para finalizar el programa...");
            Console.ReadKey();
        }
    }
}
