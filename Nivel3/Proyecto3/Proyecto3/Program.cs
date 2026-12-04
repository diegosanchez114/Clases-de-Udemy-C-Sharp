namespace Proyecto3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool x= false;
            double dividendo, divisor;
            double resultado;

            //Condcion IF
            double numero;

            Console.Write("Por favor escribe el numero si es positivo o negativo: ");
            numero = Convert.ToDouble(Console.ReadLine());

            if(numero > 0)
            {
                Console.WriteLine("El numero es positivo");
            }

            if(numero < 0)
            {
                Console.WriteLine("El numero es negativo");
            }

            Console.Write("Digita el valor del dividendo: ");
            dividendo= Convert.ToDouble(Console.ReadLine());

            Console.Write("Digita el valor del divisor:");
            divisor = Convert.ToDouble(Console.ReadLine());

            if (divisor != 0)
            {
                resultado = dividendo / divisor;

                Console.WriteLine("El resultado de la division es: {0}", resultado);
            }
            
        }
    }
}
