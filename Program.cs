using System;
using System.Collections.Generic;

class ListaGenerica
{
    private List<object> elementos;

    public ListaGenerica()
    {
        elementos = new List<object>();
    }

    // Agregar un elemento a la lista
    public void Agregar(object item)
    {
        elementos.Add(item);
        Console.WriteLine($"Elemento '{item}' agregado.");
    }

    // Eliminar un elemento de la lista
    public void Eliminar(object item)
    {
        if (elementos.Remove(item))
        {
            Console.WriteLine($"Elemento '{item}' eliminado.");
        }
        else
        {
            Console.WriteLine($"Elemento '{item}' no encontrado.");
        }
    }

    // Buscar un elemento en la lista
    public void Buscar(object item)
    {
        if (elementos.Contains(item))
        {
            Console.WriteLine($"Elemento '{item}' encontrado en la lista.");
        }
        else
        {
            Console.WriteLine($"Elemento '{item}' no está en la lista.");
        }
    }

    // Mostrar todos los elementos
    public void Mostrar()
    {
        Console.WriteLine("Contenido de la lista:");
        foreach (var item in elementos)
        {
            Console.WriteLine($"- {item}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ListaGenerica lista = new ListaGenerica();

        // Agregar elementos (números y palabras)
        lista.Agregar("Hola");
        lista.Agregar(42);
        lista.Agregar("Mundo");
        lista.Agregar(3.14);

        // Mostrar lista
        lista.Mostrar();

        // Buscar elementos
        lista.Buscar("Hola");
        lista.Buscar(100);

        // Eliminar elementos
        lista.Eliminar(42);
        lista.Eliminar("NoExiste");

        // Mostrar lista actualizada
        lista.Mostrar();
    }
}
