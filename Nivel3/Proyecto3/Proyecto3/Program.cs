namespace Proyecto3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool x = false;
            double dividendo, divisor;
            double resultado;
            byte edad;
            decimal num1, num2, resultadoOperaciones = 0M;
            byte opcion;
            bool p = true;
            bool bateria;
            bool q, r;
            q = false;
            r = true;
            float calExamen, calPrepa = 0F;

            byte edad2;
            bool licencia;

            //Condcion IF
            double numero;

            //Ejercicio de propulsion
            float energia;
            bool propulsorIzquierdo, propulsorDerecho;


            Console.Write("Por favor escribe el numero si es positivo o negativo: ");
            numero = Convert.ToDouble(Console.ReadLine());

            if (numero > 0)
            {
                Console.WriteLine("El numero es positivo");
            }

            if (numero < 0)
            {
                Console.WriteLine("El numero es negativo");
            }

            Console.Write("Digita el valor del dividendo: ");
            dividendo = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digita el valor del divisor: ");
            divisor = Convert.ToDouble(Console.ReadLine());

            if (divisor != 0)
            {
                resultado = dividendo / divisor;

                Console.WriteLine("{0}/{1}= {2}", dividendo, divisor, resultado);
            }

            else
            {
                Console.WriteLine("No se puede dividir por 0");
            }

            //Condicion if con edades
            Console.Write("Digite su edad para validar si es mayor o menor: ");
            edad = Convert.ToByte(Console.ReadLine());

            if (edad >= 18)
            {
                Console.WriteLine("Usted es mayor de edad en Colombia");
            }

            else
            {
                Console.WriteLine("Usted es menor de edad en Colombia");
            }

            //Crear un programa para que eliga una de las 4 operaciones
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación");
            Console.WriteLine("4. División");
            Console.Write("Escoge una opcion:");
            opcion = Convert.ToByte(Console.ReadLine());

            Console.Write("Dame el primer número: ");
            num1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Dame el segundo numero: ");
            num2 = Convert.ToDecimal(Console.ReadLine());

            if (opcion == 1)
            {
                resultadoOperaciones = num1 + num2;
                Console.WriteLine("{0} + {1} = {2}", num1, num2, resultadoOperaciones);
            }

            else if (opcion == 2)
            {
                resultadoOperaciones = num1 - num2;
                Console.WriteLine("{0} - {1} = {2}", num1, num2, resultadoOperaciones);
            }

            else if (opcion == 3)
            {
                resultadoOperaciones = num1 * num2;
                Console.WriteLine("{0} * {1} = {2}", num1, num2, resultadoOperaciones);
            }

            else if (opcion == 4)
            {
                if (num2 != 0)
                {
                    resultadoOperaciones = num1 / num2;
                    Console.WriteLine("{0} / {1} = {2}", num1, num2, resultadoOperaciones);
                }
                else
                {
                    Console.WriteLine("No es posible dividir entre 0");
                }
            }

            else
            {
                Console.WriteLine("Digito un numero que no existe en el menu");
            }

            Console.WriteLine(!p);



            Console.Write("Hay bateria? (true/false): ");
            bateria = Convert.ToBoolean(Console.ReadLine());

            if (bateria == false)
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
            licencia = Convert.ToBoolean(Console.ReadLine());

            if (edad2 >= 18 && licencia == true)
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

            //Ejercicio de propulsion
            Console.Write("Ingrese el nivel de energia (%): ");
            energia = Convert.ToSingle(Console.ReadLine());

            Console.WriteLine("¿El propulsor izquierdo esta en buen estado?: ");
            propulsorIzquierdo = Convert.ToBoolean(Console.ReadLine());

            Console.WriteLine("¿El propulsor derecho esta en buen estado?: ");
            propulsorDerecho = Convert.ToBoolean(Console.ReadLine());

            if ((propulsorDerecho && propulsorIzquierdo == true) && (energia >= 75))
            {
                Console.WriteLine("Puedes despegar");
            }

            else if ((propulsorDerecho || propulsorIzquierdo == true) && (energia == 100))
            {
                Console.WriteLine("Puedes despegar");
            }

            else
            {
                Console.WriteLine("Lo siento, no es seguro despegar");
            }

            //Instruccion switch
            string color;

            Console.Write("Ingresa el color RGB para darte su código: ");
            color = Console.ReadLine();

            switch (color)
            {
                case "Red":
                case "red":
                case "RED":
                    Console.WriteLine("El codigo RGB para {0} es: 255, 0, 0", color);
                    break;

                case "Green":
                case "GREEN":
                case "green":
                    Console.WriteLine("El codigo RGB para {0} es: 0, 255, 0", color);
                    break;

                case "Blue":
                case "BLUE":
                case "blue":
                    Console.WriteLine("El codigo RGB para {0} es: 0, 0, 255", color);
                    break;

                default:
                    Console.WriteLine("No se encontro el color RGB para el valor {0}, intenta de nuevo", color);
                    break;
            }

            //Crear un programa para que eliga una de las 4 operaciones
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación");
            Console.WriteLine("4. División");
            Console.Write("Escoge una opcion:");
            opcion = Convert.ToByte(Console.ReadLine());

            Console.Write("Dame el primer número: ");
            num1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Dame el segundo numero: ");
            num2 = Convert.ToDecimal(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    resultadoOperaciones = num1 + num2;
                    Console.WriteLine("{0} + {1} = {2}", num1, num2, resultadoOperaciones);
                    break;

                case 2:
                    resultadoOperaciones = num1 - num2;
                    Console.WriteLine("{0} - {1} = {2}", num1, num2, resultadoOperaciones);
                    break;

                case 3:
                    resultadoOperaciones = num1 * num2;
                    Console.WriteLine("{0} * {1} = {2}", num1, num2, resultadoOperaciones);
                    break;

                case 4:
                    if (num2 != 0)
                    {
                        resultadoOperaciones = num1 / num2;
                        Console.WriteLine("{0} / {1} = {2}", num1, num2, resultadoOperaciones);
                    }
                    else
                    {
                        Console.WriteLine("No es posible dividir entre 0");
                    }
                    break;

                default:
                    Console.WriteLine("Digito un numero que no existe en el menu");
                    break;
            }

            //Valores constantes
            const int a = 20;


            //Tarea 1 mes con switch
            byte mes;

            Console.Write("Digite el numero del mes indicado: ");
            mes = Convert.ToByte(Console.ReadLine());

            switch (mes)
            {
                case 1:
                    Console.WriteLine("{0} corresponde a Enero", mes);
                    break;

                case 2:
                    Console.WriteLine("{0} corresponde a Febrero", mes);
                    break;

                case 3:
                    Console.WriteLine("{0} corresponde a Marzo", mes);
                    break;

                case 4:
                    Console.WriteLine("{0} corresponde a Abril", mes);
                    break;

                case 5:
                    Console.WriteLine("{0} corresponde a Mayo", mes);
                    break;

                case 6:
                    Console.WriteLine("{0} corresponde a Junio", mes);
                    break;

                case 7:
                    Console.WriteLine("{0} corresponde a Julio", mes);
                    break;

                case 8:
                    Console.WriteLine("{0} corresponde a Agosto", mes);
                    break;

                case 9:
                    Console.WriteLine("{0} corresponde a Septiembre", mes);
                    break;

                case 10:
                    Console.WriteLine("{0} corresponde a Octubre", mes);
                    break;

                case 11:
                    Console.WriteLine("{0} corresponde a Noviembre", mes);
                    break;

                case 12:
                    Console.WriteLine("{0} corresponde a Diciembre", mes);
                    break;

                default:
                    Console.WriteLine("El valor {0} no corresponde a ningun mes", mes);
                    break;
            }

            //Definir si el numero es par o impar
            long validarNumero;

            Console.Write("Por favor indicanos el valor del numero si es par o impar: ");
            validarNumero = Convert.ToInt64(Console.ReadLine());

            if (validarNumero % 2 == 0)
            {
                Console.WriteLine("El numero es par");
            }

            else
            {
                Console.WriteLine("El numero es impar");
            }

            //Precio del estacionamiento
            float cantidadMinutos;

            Console.Write("Por favor indicanos cuantos minutos lleva en el parqueadero: ");
            cantidadMinutos = Convert.ToSingle(Console.ReadLine());

            if (cantidadMinutos >= 0 && cantidadMinutos <= 60)
            {
                Console.WriteLine("El valor a pagar es $5.00");
            }

            else if (cantidadMinutos > 60 && cantidadMinutos <= 120)
            {
                Console.WriteLine("El valor a pagar es $15.00");
            }

            else if (cantidadMinutos > 120)
            {
                Console.WriteLine("El valor a pagar es $40.00");
            }

            else
            {
                Console.WriteLine("Digito un valor que no corresponde a minutos");
            }
        }
    }
}