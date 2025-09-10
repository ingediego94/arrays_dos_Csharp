namespace arrays_dos;

public class Funciones
{

    public static void examples()
    {
        int suma = Sumar(5, 6);
        Console.WriteLine($"La suma de los nros es: {suma}");
    }

    public static void exampleMulti()
    {
        double multi = Multiplicar(2, 3);
        Console.WriteLine($"La multiplicacion de los numeros es: {multi}");
    }
    public static int Sumar(int a, int b)
    {
        return a + b;
    }

    public static double Multiplicar(double a, double b, double c = 1)
    {
        return a * b * c;
    }

    public static double Division(double a, double b)
    {
        return a / b;
    }
    
}