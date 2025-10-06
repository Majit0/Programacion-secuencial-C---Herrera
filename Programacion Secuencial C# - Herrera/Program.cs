internal class Program
{
    private static void Main(string[] args)
    {

        Console.WriteLine("Ejercicio 1");
        int lado1;
        Console.WriteLine("Ingrese el tamaño del lado del cuadrado");
        lado1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Lado1: " + lado1);

        int cuadrado = lado1 * 4;

        Console.WriteLine("El perimetro del cuadrado mide: " + cuadrado);

        Console.WriteLine("Ejercicio 2");
        int num1;
        int num2;
        int num3;
        int num4;

        Console.WriteLine("Ingrese cuatro numeros");

        num1 = Convert.ToInt32(Console.ReadLine());
        num2 = Convert.ToInt32(Console.ReadLine());
        num3 = Convert.ToInt32(Console.ReadLine());
        num4 = Convert.ToInt32(Console.ReadLine());

        int sum = num1 + num2;
        int prod = num3 * num4;

        Console.WriteLine("La suma de los primeros dos numeros es: " + sum);
        Console.WriteLine("El producto de los ultimos dos numeros es: " + prod);

        Console.WriteLine("Ejercicio 3");
        float num5;
        float num6;
        float num7;
        float num8;

        Console.WriteLine("Ingrese cuatro numeros");
        num5 = Convert.ToSingle(Console.ReadLine());
        num6 = Convert.ToSingle(Console.ReadLine());
        num7 = Convert.ToSingle(Console.ReadLine());
        num8 = Convert.ToSingle(Console.ReadLine());

        float suma = num5 + num6 + num7 + num8;
        float prom = suma / 4;
        Console.WriteLine("La suma de los numeros es: " + suma);
        Console.WriteLine("El promedio de los numeros es: " + prom);

        Console.WriteLine("Ejercicio 4");

        string art;
        int precio;
        int cant;
        int preciototal;

        Console.WriteLine("Ingrese el nombre del articulo");
        art = Console.ReadLine();
        Console.WriteLine("Ingrese el precio del articulo");
        precio = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ingrese la cantidad que va a comprar del articulo");
        cant = Convert.ToInt32(Console.ReadLine());

        preciototal = precio * cant;
        Console.WriteLine("Articulo: " + art);
        Console.WriteLine("Precio total: " + preciototal);

    }
}