using System.Collections;

namespace arrays_dos;

public class ArrayList_1
{
    public static void ExamplesList2()
    {
        ArrayList name = new ArrayList();
        name.Add(1000);
        name.Add("Hola mundo querido");
        name.Add(3.1416);
        name.Add(true);

        foreach (var nombre in name)
        {
            Console.WriteLine(nombre);
        }
    }
}