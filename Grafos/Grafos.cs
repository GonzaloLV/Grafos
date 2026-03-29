using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grafos
{
     class Grafos
    {
        public Nodo inicio;
        public Grafos() 
        {
            inicio = null;
        }
        public Nodo InsertadNodo(Nodo grafo,int valor)
        {
            Nodo nuevo=new Nodo();
            nuevo.dato = valor;
            nuevo.sgte = null;
            nuevo.ady = null;
            if(inicio == null) 
            {
                inicio = nuevo;
            }
            else
            {
                Nodo ultimo = inicio;
                while(ultimo.sgte != null) 
                {
                    ultimo.sgte= nuevo;
                }
            }
            return inicio;
        }
    }
}
