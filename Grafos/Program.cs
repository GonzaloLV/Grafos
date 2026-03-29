using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grafos
{
    internal class Program
    {


        static void Main(string[] args)
        {
            Console.WriteLine("Grafos");
            int n, a;
            int valor,origen,destino;
            Nodo grafo = new Nodo();
            grafo = null;
            Console.WriteLine("Ingrese cantidad de Nodos de grafos: ");
            n=int.Parse(Console.ReadLine());
            for(int i = 0; i < n; i++) 
            {
                Console.WriteLine("Ingrese nodo: ");
                valor = int.Parse(Console.ReadLine());
                grafo=InsertarNodo(grafo, valor);

            }
            Console.WriteLine("Ingrese la cantidad de aristas: ");
            a= int.Parse(Console.ReadLine());
            for(int i=0; i < a; i++)
            {
                Console.WriteLine("Ingrese arista("+i+")");
                Console.WriteLine("Ingrese origen");
                origen = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese Destino");
                destino = int.Parse(Console.ReadLine());
                //InsertarArista(grafo,origen,destino);
            }
            Console.WriteLine("///////////////////////////////////////");
            MostrarGrafo(grafo);
            Console.ReadLine();
        }
        public static void MostrarGrafo(Nodo grafo)
        {
            Nodo actual = grafo;
            //Arista aristaActual;

            while (actual != null)
            {
                Console.WriteLine(actual.dato);
                //Arista
                actual = actual.sgte;
            }
        }
        public static Nodo InsertarNodo(Nodo grafo, int valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = valor;
            nuevo.sgte = null;
            nuevo.ady = null;
            if (grafo == null)
            {
                grafo = nuevo;
            }
            else
            {
                Nodo ultimo = grafo;
                while (ultimo.sgte != null)
                {
                    ultimo = ultimo.sgte;
                }
                ultimo.sgte = nuevo;
            }
            return grafo;
        }
    }
}
