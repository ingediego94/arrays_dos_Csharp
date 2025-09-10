namespace arrays_dos
{
    class Program
    {
        public static void Main(string[] args)
        {

            // Arrays   = Definido (que se usa)
            // List<T>  = Definir el tipo de dato. (usar)
            // ArrayList    = No se define el tipo de dato. (Usar el tipo de dato)

            // Los arrays se pueden crear para cada tipo de datos: int, string, double + []

            List<string> nombres = new List<string>();


            // Llamamos a una funcion que esta alojada en otra clase:
            Funciones.examples();

            Funciones.exampleMulti();

            Console.WriteLine(Funciones.Division(4, 3));

            List.examplesList();

            Edades.edadesList();
            
            
            
            // Imprimir las notas de ciclos:
            Ciclos.ciclos();

            
            // Imprimir ciclosPares
            Ciclos.ciclosPares();
            Console.WriteLine("----------");
            
            // Imprimir ciclosParesDecremento
            Ciclos.ciclosParesDecremento();
            Console.WriteLine("---");
            
            // Imprimir de 3 en tres
            Ciclos.ciclosTresEnTres();
            Console.WriteLine("----");
            
            // Imprimir ciclo while
            Ciclos.cicloWhile();
            Console.WriteLine("----");
            
            // Suma de numeros con while
            // Ciclos.SumaContadorWhile();
            Console.WriteLine("----");
            
            // ciclo While nombres
            Ciclos.WhileNombres();
            Console.WriteLine("----");
            
            //
            
            Console.WriteLine("----");

        }
    }
}