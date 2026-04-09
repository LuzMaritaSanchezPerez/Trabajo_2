using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace RetoSemanal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;

            ListaSimple lista1 = new ListaSimple();
            ListaSimple lista2 = new ListaSimple();
            ListaSimple lista3 = new ListaSimple();

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[========== MENU ==========]");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("1. Insertar Lista 1");
                Console.WriteLine("2. Insertar Lista 2");
                Console.WriteLine("3. Mostrar Listas");
                Console.WriteLine("4. Combinar Listas");
                Console.WriteLine("5. Modificar Valor");
                Console.WriteLine("0. Salir");
                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Ingrese una opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese numero Lista 1: ");
                        int n1 = int.Parse(Console.ReadLine());
                        lista1.Ingresar(n1);
                        break;

                    case 2:
                        Console.Write("Ingrese numero Lista 2: ");
                        int n2 = int.Parse(Console.ReadLine());
                        lista2.Ingresar(n2);
                        break;

                    case 3:
                        Console.WriteLine("Lista 1:");
                        lista1.Mostrar();

                        Console.WriteLine("\nLista 2:");
                        lista2.Mostrar();

                        Console.WriteLine("\nLista Combinada:");
                        lista3.Mostrar();
                        Console.ReadKey();
                        break;

                    case 4:
                        lista3 = ListaSimple.Combinar(lista1, lista2);
                        Console.WriteLine("Listas combinadas correctamente");
                        Console.ReadKey();
                        break;

                    case 5:
                        Console.Write("Valor a modificar: ");
                        int viejo = int.Parse(Console.ReadLine());

                        Console.Write("Nuevo valor: ");
                        int nuevo = int.Parse(Console.ReadLine());

                        lista3.Modificar(viejo, nuevo);
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 0);
        }

    }
    
}
