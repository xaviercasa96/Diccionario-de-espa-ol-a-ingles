using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, string> diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    static void Main(string[] args)
    {
        InicializarDiccionario();

        string opcion = "";
        while (opcion != "0")
        {
            Console.Clear();
            Console.WriteLine("================ MENU ================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("\nSeleccione una opción: ");
            opcion = Console.ReadLine();

            if (opcion == "1") TraducirFrase();
            else if (opcion == "2") AgregarPalabra();
            else if (opcion == "0") break;
        }
    }

    static void InicializarDiccionario()
    {
        // IMPORTANTE: La llave es la palabra en ESPAÑOL y el valor es en INGLÉS
        diccionario.Add("tiempo", "time");
        diccionario.Add("persona", "person");
        diccionario.Add("año", "year");
        diccionario.Add("día", "day");
        diccionario.Add("cosa", "thing");
        diccionario.Add("hombre", "man");
        diccionario.Add("mundo", "world");
        diccionario.Add("vida", "life");
        diccionario.Add("mano", "hand");
        diccionario.Add("ojo", "eye");
        diccionario.Add("semana", "week");
        diccionario.Add("trabajo", "work");
    }

    static void TraducirFrase()
    {
        Console.Write("\nIngrese la frase a traducir: ");
        string frase = Console.ReadLine();
     
        string[] palabras = frase.Split(' ');
        List<string> resultado = new List<string>();

        foreach (string p in palabras)
        {
            string limpia = p.Trim(new char[] { '.', ',', '!', '?', ';', ':' });
            
            if (diccionario.ContainsKey(limpia))
            {
               
                string traducida = p.Replace(limpia, diccionario[limpia]);
                resultado.Add(traducida);
            }
            else
            {
                resultado.Add(p);
            }
        }

        Console.WriteLine("\nTraducción esperada (parcial):");
        Console.WriteLine(string.Join(" ", resultado));
        Console.WriteLine("\nPresione Enter para volver al menú...");
        Console.ReadLine();
    }
    static void AgregarPalabra()
    {
        Console.Write("\nIngrese la palabra en ESPAÑOL: ");
        string esp = Console.ReadLine().Trim();
        Console.Write("Ingrese su traducción al INGLÉS: ");
        string ing = Console.ReadLine().Trim();

        if (!diccionario.ContainsKey(esp))
        {
            diccionario.Add(esp, ing);
            Console.WriteLine("¡Palabra agregada!");
        }
        else
        {
            Console.WriteLine("Esa palabra ya existe.");
        }
        Console.ReadLine();
    }
}
