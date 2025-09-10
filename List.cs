namespace arrays_dos;

public class List
{
    public static void examplesList()
    {
        List<string> frutas = new List<string> { "banano", "peras", "manzana", "mango" };
        // Console.WriteLine(frutas);       // Esto no funciona.

        // aplicamos un metodo para eliminar un elemento de la lista:
        frutas.Remove("banano");
        
        foreach (string fru in frutas)
        {
            Console.WriteLine(fru);
        }
    }
}