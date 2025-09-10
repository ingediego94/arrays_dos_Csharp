namespace arrays_dos;

public class Ciclos
{
    public static void ciclos()
    {
        // Recorrer notas:
        int[] notas = { 11, 23, 54, 66, 21 };
        
        for (int i = 0; i < notas.Length; i++)
        {
            Console.WriteLine($" Las notas son: {notas[i]}");
        }
        
    }
    
    public static void ciclosPares()
    {
        // de 2 en 2 hasta 20
        for (int i = 2; i < 21; i += 2)
        {
            Console.WriteLine($"{i}");
        }
    }


    public static void ciclosParesDecremento()
    {
        // de 2 en 2 en decremento:
        for (int i = 50; i >= 0; i -= 2)
        {
            Console.WriteLine($"{i}");
        }
    }

    public static void ciclosTresEnTres()
    {
        // de 3 en 3 y muestra solo pares:
        for (int i = 0; i <= 50; i += 3)
        {
            if (i % 2 == 0)  Console.WriteLine($"Par: {i}");
            else Console.WriteLine($"Impar: {i}");

        }
    }


    public static void cicloWhile()
    {
        // WHILE:
        int contador = 0;
        while (contador < 3)
        {
            Console.WriteLine($"El contador es: {contador}");
            contador++;
        }
    }


    public static void SumaContadorWhile()
    {
        int numeroIngresado;
        int contador = 0;
        int sumaNumeros = 0;

        Console.WriteLine("Ingresa un numero: ");
        numeroIngresado = Convert.ToInt32(Console.ReadLine());
        while (numeroIngresado != 0)
        {
            sumaNumeros += numeroIngresado;
            contador++;
            Console.WriteLine("Ingresa un numero: ");
            numeroIngresado = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine($"Ingresaste {contador} numeros.");
        Console.WriteLine($"La suma de todos los numeros ingresados es: {sumaNumeros}");
    }



    // Metodo para clasificar nombres de hombres y mujeres:
    public static void WhileNombres()
    {
        // Declarando listas:
        List<string> listaHombres = new List<string>();
        List<string> listaMujeres = new List<string>();
        
        // Contadores:
        int hombresCont = listaHombres.Count();
        int mujeresCont = listaMujeres.Count();
        

        while (true)
        {
            // Pedida datos
            Console.Write("Ingresa el nombre: ");
            string nombre = Console.ReadLine().ToLower().Trim();
        
            Console.Write("Ingresa el genero (m/f): ");
            char genero = Convert.ToChar(Console.ReadLine().ToLower().Trim());

            if (nombre != "roberto" && nombre != "emilcen")
            {
                if (genero == 'm')
                {
                    listaHombres.Add(nombre);
                    hombresCont += 1;
                }
                else if (genero == 'f')
                {
                    listaMujeres.Add(nombre);
                    mujeresCont += 1;
                }
                else
                {
                    Console.WriteLine("Error de género.");
                }
 

            }
            else 
            {
                Console.WriteLine("---------");
                Console.WriteLine("Debes plata, paga por favor.");
                Console.WriteLine($"El total de hombres es: {hombresCont}");
                Console.WriteLine($"El listado de hombres es: {string.Join(", ",listaHombres)}");   //foreach
                // foreach (string nameHom in listaHombres)
                // {
                //     Console.WriteLine(nameHom);
                // }

                Console.WriteLine("---------");
                Console.WriteLine($"El total de mujeres es: {mujeresCont}");
                Console.WriteLine($"El listado de mujeres: ");   //foreach
                foreach (string nameMuj in listaMujeres)
                {
                    Console.Write(nameMuj);
                    Console.Write(", ");
                }
                
                
                break;
            }
            

            
            
        }
        
        



    }
}