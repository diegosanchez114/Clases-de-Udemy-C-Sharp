using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Precalentar el Horno");
            Console.WriteLine("2. Mezclar harina y mantequilla");
            Console.WriteLine("3. Agregar azúcar y un huevo");
            Console.WriteLine("4. Amasar la mezcla");
            Console.WriteLine("5. Darles forma y colocar en charola");
            Console.WriteLine("6. Hornear durante 10 minutos");

            Console.Write("Creacion de galletas");
            Console.Write("Creacion de galletas2");
            Console.WriteLine("");

            //Comentarios
            int numeroLibros;
            int librosNiños= 3000;
            int librosMatematicas= 4000;

            int numeroA= 200, numeroB= 120;
            double promedioFinal;

            numeroLibros = 500 +1;
            char salon;

            salon = 'A';
            string saludo = "Hola";

            bool x = false;

            decimal promedioExamenes = 8.5m;
            float promedioExamenes2 = 7.3F;

            Console.WriteLine(promedioExamenes);

            //cadena de valores
            Console.WriteLine("el valor del float es: {0}, saludo de x persona {1}" , promedioExamenes2, saludo);

            Console.WriteLine("Lorem Ipsum es simplemente el texto de relleno de las imprentas y archivos de texto. Lorem Ipsum ha sido el texto de relleno estándar de las industrias desde el año 1500, cuando un impresor (N. del T. persona que se dedica a la imprenta) desconocido usó una galería de textos y los mezcló de tal manera que logró hacer un libro de textos especimen. No sólo sobrevivió 500 años, sino que tambien ingresó como texto de relleno en documentos electrónicos, quedando esencialmente igual al original. Fue popularizado en los 60s con la creación de las hojas \"Letraset\", las cuales contenian pasajes de Lorem Ipsum, y más recientemente con software de autoedición, como por ejemplo Aldus PageMaker, el cual incluye versiones de Lorem Ipsum.");

            Console.WriteLine(librosNiños + librosMatematicas);

            int numero1 = 35;
            int numero2 = 456;
            int resultadoSuma = numero1 + numero2;
            int resultadoResta = numero1 - numero2;
            int resultadoProducto = numero1 * numero2;
            float resultadoDivision =  (float) numero1 / (float) numero2; //Tambien se puede añadiendo un .0 a cualquiera de los dos valores
            float resultadoResiduo = (float)numero1 % (float)numero2;

            //suma
            Console.WriteLine("La suma de dos valores es con el operador +: {0}", resultadoSuma);
            Console.WriteLine("La resta de dos valores es con el operador -: {0}", resultadoResta);
            Console.WriteLine("La multiplicacion de dos valores es con el operador *: {0}", resultadoProducto);
            Console.WriteLine("La dvision de dos valores es con el operador /: {0}", resultadoDivision);
            Console.WriteLine("Concatenar palabras {0}{1} +", salon, saludo);
            Console.WriteLine("El residuo de dos valores es con el operador %: {0}", resultadoResiduo);

            Console.Write("Cual es su nombre: ");
            string recibirVariable= Console.ReadLine();

            Console.WriteLine("Su nombre es {0}",recibirVariable);

            string entrada;
            int num1= 5, num2, resultado;

            Console.Write("Dame un numero para sumarlo: ");
            entrada= Console.ReadLine();

            //Clase Convert del namespace System
            num2 = Convert.ToInt32(entrada);
            resultado = num1 + num2;

            Console.Write("El resultado de la suma es: " + resultado);


        }
    }
}
