using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grafos{
    class Program{
        static void Main(string[] args){
            Console.WriteLine("Grafos");
            int n, a;
            int valor, origen, destino; //pueden ser char, string u otro tipo de dato
            Nodo grafo = new Nodo();
            grafo = null;
            Console.WriteLine("Ingrese cantidad de nodos del grafo:");
            n = int.Parse(Console.ReadLine());
            for(int i = 0; i < n; i++){
                Console.WriteLine("Ingrese nodo: ");
                valor= int.Parse(Console.ReadLine());
                grafo=InsertarNodo(grafo, valor);
            }

            Console.WriteLine("Ingrese cantidad de aristas:");
            a = int.Parse(Console.ReadLine());
            for(int i = 0; i < a; i++){
                Console.WriteLine("Ingrese arista("+i+")");
                Console.WriteLine("Ingrese origen");
                origen = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese destino");
                destino = int.Parse(Console.ReadLine());
                InsertarArista(grafo, origen, destino);
            }
            Console.WriteLine("///////////////////////////////////////");
            MostrarGrafo(grafo);
            Console.ReadKey();
        }

        public static void MostrarGrafo(Nodo grafo){
            Nodo actual = grafo;
            Arista aristaActual;
            while (actual != null){
                Console.WriteLine(actual.dato);
                aristaActual = actual.ady;
                while(aristaActual != null)
                {
                    Console.WriteLine("->" + aristaActual.destino);
                    aristaActual = aristaActual.sgte;
                }
                actual = actual.sgte;
            }
        }
        public static Nodo InsertarNodo(Nodo grafo, int valor){
            Nodo nuevo = new Nodo();
            nuevo.dato = valor;
            nuevo.sgte = null;
            nuevo.ady = null;
            if (grafo == null){
                grafo = nuevo;
            }
            else{
                Nodo ultimo = grafo;
                while (ultimo.sgte != null){
                    ultimo = ultimo.sgte;
                }
                ultimo.sgte = nuevo;
            }
            return grafo;
        }
        public static Nodo obtenerNodo(Nodo grafo, int origen)
        {
            Nodo nodo = grafo;
            while(nodo != null && nodo.dato != origen)
            {
                nodo = nodo.sgte;
            }
            return nodo;
        }
        public static Arista obtenerArista(Nodo nodoOrigen, Nodo nodoDestino)
        {
            Arista arista = nodoOrigen.ady;
            while (arista != null && arista.destino != nodoDestino.dato)
            {
                arista = arista.sgte;
            }
            return arista;
        }
        public static Arista InsertarArista(Nodo grafo, int origen, int destino)
        {
            Nodo nodoOrigen = obtenerNodo(grafo, origen);
            Nodo nodoDestino = obtenerNodo(grafo, destino);

            if (nodoOrigen != null && nodoDestino != null)
            {
                if(obtenerArista(nodoOrigen, nodoDestino) == null){
                    Arista nuevaArista = new Arista();
                    nuevaArista.sgte = null;
                    nuevaArista.destino = nodoDestino.dato;

                    if (nodoOrigen.ady == null)
                    {
                        nodoOrigen.ady = nuevaArista;
                    }
                    else
                    {
                        Arista ultimaArista = nodoOrigen.ady;
                        while(ultimaArista.sgte != null)
                        {
                            ultimaArista = ultimaArista.sgte;
                        }
                        ultimaArista.sgte = nuevaArista;
                    }
                    return nuevaArista;
                }
            }
            return null;
        }
    }
}
