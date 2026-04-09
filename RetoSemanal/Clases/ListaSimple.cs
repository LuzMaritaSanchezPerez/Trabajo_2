using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaSimple
    {
        private Nodo primero;

        // INSERTAR SIN REPETIDOS
        public void Ingresar(int elemento)
        {
            if (Existe(elemento))
            {
                Console.WriteLine("El numero ya existe");
                return;
            }

            Nodo nuevo = new Nodo();
            nuevo.valor = elemento;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo actual = primero;
                while (actual.siguiente != null)
                {
                    actual = actual.siguiente;
                }
                actual.siguiente = nuevo;
            }
        }

        // VALIDAR EXISTENCIA
        public bool Existe(int valor)
        {
            Nodo actual = primero;

            while (actual != null)
            {
                if (actual.valor == valor)
                {
                    return true;
                }
                actual = actual.siguiente;
            }
            return false;
        }

        // MOSTRAR
        public void Mostrar()
        {
            Nodo actual = primero;

            if (actual == null)
            {
                Console.WriteLine("Lista vacia");
                return;
            }

            while (actual != null)
            {
                Console.WriteLine(actual.valor);
                actual = actual.siguiente;
            }
        }
        // MODIFICAR
        public void Modificar(int viejo, int nuevo)
        {
            Nodo actual = primero;

            while (actual != null)
            {
                if (actual.valor == viejo)
                {
                    actual.valor = nuevo;
                    Console.WriteLine("Valor modificado correctamente");
                    return;
                }
                actual = actual.siguiente;
            }

            Console.WriteLine("Valor no encontrado");
        }

        // COMBINAR LISTAS
        public static ListaSimple Combinar(ListaSimple l1, ListaSimple l2)
        {
            ListaSimple nueva = new ListaSimple();

            Nodo a = l1.primero;
            Nodo b = l2.primero;

            while (a != null)
            {
                nueva.Ingresar(a.valor);
                a = a.siguiente;
            }

            while (b != null)
            {
                nueva.Ingresar(b.valor);
                b = b.siguiente;
            }

            nueva.Ordenar();
            return nueva;
        }
        // ORDENAR ASCENDENTE
        public void Ordenar()
        {
            Nodo i = primero;

            while (i != null)
            {
                Nodo j = i.siguiente;

                while (j != null)
                {
                    if (i.valor > j.valor)
                    {
                        int aux = i.valor;
                        i.valor = j.valor;
                        j.valor = aux;
                    }
                    j = j.siguiente;
                }

                i = i.siguiente;
            }
        }
    }
}
