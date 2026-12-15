namespace Proyecto3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool x= false;
            double dividendo, divisor;
            double resultado;
            byte edad;
            decimal num1, num2, resultadoOperaciones= 0M;
            byte opcion;
            bool p= true;
            bool bateria;
            bool q, r;
            q = false;
            r = true;
            float calExamen, calPrepa = 0F;

            byte edad2;
            bool licencia;

            //Condcion IF
            double numero;

            //Console.Write("Por favor escribe el numero si es positivo o negativo: ");
            //numero = Convert.ToDouble(Console.ReadLine());

            //if(numero > 0)
            //{
            //    Console.WriteLine("El numero es positivo");
            //}

            //if(numero < 0)
            //{
            //    Console.WriteLine("El numero es negativo");
            //}

            //Console.Write("Digita el valor del dividendo: ");
            //dividendo= Convert.ToDouble(Console.ReadLine());

            //Console.Write("Digita el valor del divisor: ");
            //divisor = Convert.ToDouble(Console.ReadLine());

            //if (divisor != 0)
            //{
            //    resultado = dividendo / divisor;

            //    Console.WriteLine("{0}/{1}= {2}", dividendo, divisor, resultado);
            //}

            //else
            //{
            //    Console.WriteLine("No se puede dividir por 0");
            //}

            ////Condicion if con edades
            //Console.Write("Digite su edad para validar si es mayor o menor: ");
            //edad = Convert.ToByte(Console.ReadLine());

            //if (edad >= 18)
            //{
            //    Console.WriteLine("Usted es mayor de edad en Colombia");
            //}

            //else
            //{
            //    Console.WriteLine("Usted es menor de edad en Colombia");
            //}

            ////Crear un programa para que eliga una de las 4 operaciones
            //Console.WriteLine("1. Suma");
            //Console.WriteLine("2. Resta");
            //Console.WriteLine("3. Multiplicación");
            //Console.WriteLine("4. División");
            //Console.Write("Escoge una opcion:");
            //opcion = Convert.ToByte(Console.ReadLine());

            //Console.Write("Dame el primer número: ");
            //num1= Convert.ToDecimal(Console.ReadLine());

            //Console.Write("Dame el segundo numero: ");
            //num2= Convert.ToDecimal(Console.ReadLine());

            //if(opcion == 1)
            //{
            //    resultadoOperaciones = num1 + num2;
            //    Console.WriteLine("{0} + {1} = {2}", num1, num2, resultadoOperaciones);
            //}

            //else if (opcion == 2)
            //{
            //    resultadoOperaciones = num1 - num2;
            //    Console.WriteLine("{0} - {1} = {2}", num1, num2, resultadoOperaciones);
            //}

            //else if (opcion == 3)
            //{
            //    resultadoOperaciones = num1 * num2;
            //    Console.WriteLine("{0} * {1} = {2}", num1, num2, resultadoOperaciones);
            //}

            //else if (opcion == 4)
            //{
            //    if(num2 != 0)
            //    {
            //        resultadoOperaciones = num1 / num2;
            //        Console.WriteLine("{0} / {1} = {2}", num1, num2, resultadoOperaciones);
            //    }
            //    else
            //    {
            //        Console.WriteLine("No es posible dividir entre 0");
            //    }
            //}

            //else
            //{
            //    Console.WriteLine("Digito un numero que no existe en el menu");
            //}

            //Console.WriteLine(!p);

            

            Console.Write("Hay bateria? (true/false): ");
            bateria = Convert.ToBoolean(Console.ReadLine());

            if(bateria== false)
            {
                Console.WriteLine("Conecta el celular");
            }

            else
            {
                Console.WriteLine("Valida cuanto le queda de carga");
            }

            Console.WriteLine(q && r);

            //Validar si un usuario es mayor y tiene licencia validacion del &&
            Console.Write("¿Que edad tienes: ?: ");
            edad2 = Convert.ToByte(Console.ReadLine());

            Console.Write("¿Tiene licencia de conducir?: ");
            licencia= Convert.ToBoolean(Console.ReadLine());

            if(edad2>= 18 && licencia== true)
            {
                Console.WriteLine("Puedes Conducir");
            }
            else
            {
                Console.WriteLine("Lo siento, no puedes conducir");
            }

            //Operadaor OR ||
            Console.Write("¿Con que promedio concluiste tus estudios?: ");
            calPrepa = Convert.ToSingle(Console.ReadLine());

            Console.Write("Ingresa tu calificación de tu examen de ingreso: ");
            calExamen = Convert.ToSingle(Console.ReadLine());

            if (calPrepa >= 9 || calExamen >= 9.5)
            {
                Console.WriteLine("Felicidades, tienes la beca");
            }

            else
            {
                Console.WriteLine("Lo siento, no conseguiste la beca");
            }



        }
    }
}
