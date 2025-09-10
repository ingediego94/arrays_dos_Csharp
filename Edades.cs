namespace arrays_dos;

public class Edades
{

    public static void edadesList()
    {
        List<int> edades = new List<int> { 10, 20, 30, 40, 50 };
        foreach(int edad in edades)
        {
            Console.WriteLine(edad);
        }
    }
}