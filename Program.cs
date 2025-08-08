using System;

namespace EjerciciosCondicionales
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nSeleccione un ejercicio (1-20) o 0 para salir:");
                Console.WriteLine("1. Número positivo, negativo o cero");
                Console.WriteLine("2. Número par o impar");
                Console.WriteLine("3. Mayor de edad");
                Console.WriteLine("4. Múltiplo de 5");
                Console.WriteLine("5. Descuento por edad");
                Console.WriteLine("6. Calificación aprobatoria");
                Console.WriteLine("7. Día de la semana");
                Console.WriteLine("8. Número mayor entre dos");
                Console.WriteLine("9. Mayor entre tres números");
                Console.WriteLine("10. Clasificación de ángulos");
                Console.WriteLine("11. Cálculo de impuestos");
                Console.WriteLine("12. Clasificación de números");
                Console.WriteLine("13. Verificación de año bisiesto");
                Console.WriteLine("14. Conversión de calificaciones");
                Console.WriteLine("15. Comparación de tres longitudes");
                Console.WriteLine("16. Calculadora de descuentos");
                Console.WriteLine("17. Tipo de triángulo");
                Console.WriteLine("18. Evaluación de temperatura");
                Console.WriteLine("19. Conversión de horas a turnos");
                Console.WriteLine("20. Clasificación de IMC");

                int opcion = int.Parse(Console.ReadLine());

                if (opcion == 0) break;

                switch (opcion)
                {
                    case 1: NumeroPositivoNegativoCero(); break;
                    case 2: NumeroParImpar(); break;
                    case 3: MayorDeEdad(); break;
                    case 4: MultiploDeCinco(); break;
                    case 5: DescuentoPorEdad(); break;
                    case 6: CalificacionAprobatoria(); break;
                    case 7: DiaDeLaSemana(); break;
                    case 8: NumeroMayorEntreDos(); break;
                    case 9: MayorEntreTresNumeros(); break;
                    case 10: ClasificacionAngulos(); break;
                    case 11: CalculoImpuestos(); break;
                    case 12: ClasificacionNumeros(); break;
                    case 13: VerificacionAnioBisiesto(); break;
                    case 14: ConversionCalificaciones(); break;
                    case 15: ComparacionLongitudes(); break;
                    case 16: CalculadoraDescuentos(); break;
                    case 17: TipoTriangulo(); break;
                    case 18: EvaluacionTemperatura(); break;
                    case 19: ConversionHorasTurnos(); break;
                    case 20: ClasificacionIMC(); break;
                    default: Console.WriteLine("Opción inválida"); break;
                }
            }
        }

        static void NumeroPositivoNegativoCero()
        {
            Console.Write("Ingrese un número: ");
            int numero = int.Parse(Console.ReadLine());
            if (numero > 0) Console.WriteLine("Positivo");
            else if (numero < 0) Console.WriteLine("Negativo");
            else Console.WriteLine("Cero");
        }

        static void NumeroParImpar()
        {
            Console.Write("Ingrese un número entero: ");
            int numero = int.Parse(Console.ReadLine());
            Console.WriteLine(numero % 2 == 0 ? "Par" : "Impar");
        }

        static void MayorDeEdad()
        {
            Console.Write("Ingrese su edad: ");
            int edad = int.Parse(Console.ReadLine());
            Console.WriteLine(edad >= 18 ? "Mayor de edad" : "Menor de edad");
        }

        static void MultiploDeCinco()
        {
            Console.Write("Ingrese un número: ");
            int numero = int.Parse(Console.ReadLine());
            Console.WriteLine(numero % 5 == 0 ? "Múltiplo de 5" : "No es múltiplo de 5");
        }

        static void DescuentoPorEdad()
        {
            Console.Write("Ingrese su edad: ");
            int edad = int.Parse(Console.ReadLine());
            Console.WriteLine(edad >= 60 ? "Aplica descuento del 50%" : "No aplica descuento");
        }

        static void CalificacionAprobatoria()
        {
            Console.Write("Ingrese la calificación (0-100): ");
            int calificacion = int.Parse(Console.ReadLine());
            Console.WriteLine(calificacion >= 60 ? "Aprobado" : "Reprobado");
        }

        static void DiaDeLaSemana()
        {
            Console.Write("Ingrese un número del 1 al 7: ");
            int dia = int.Parse(Console.ReadLine());
            switch (dia)
            {
                case 1: Console.WriteLine("Lunes"); break;
                case 2: Console.WriteLine("Martes"); break;
                case 3: Console.WriteLine("Miércoles"); break;
                case 4: Console.WriteLine("Jueves"); break;
                case 5: Console.WriteLine("Viernes"); break;
                case 6: Console.WriteLine("Sábado"); break;
                case 7: Console.WriteLine("Domingo"); break;
                default: Console.WriteLine("Número inválido"); break;
            }
        }

        static void NumeroMayorEntreDos()
        {
            Console.Write("Ingrese el primer número: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            int b = int.Parse(Console.ReadLine());
            if (a > b) Console.WriteLine($"El mayor es: {a}");
            else if (b > a) Console.WriteLine($"El mayor es: {b}");
            else Console.WriteLine("Son iguales");
        }

        static void MayorEntreTresNumeros()
        {
            Console.Write("Ingrese el primer número: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el tercer número: ");
            int c = int.Parse(Console.ReadLine());
            int mayor = a;
            if (b > mayor) mayor = b;
            if (c > mayor) mayor = c;
            Console.WriteLine($"El mayor es: {mayor}");
        }

        static void ClasificacionAngulos()
        {
            Console.Write("Ingrese el valor del ángulo en grados: ");
            int angulo = int.Parse(Console.ReadLine());
            if (angulo < 90) Console.WriteLine("Ángulo agudo");
            else if (angulo == 90) Console.WriteLine("Ángulo recto");
            else if (angulo < 180) Console.WriteLine("Ángulo obtuso");
            else if (angulo == 180) Console.WriteLine("Ángulo llano");
            else Console.WriteLine("Ángulo inválido");
        }

        static void CalculoImpuestos()
        {
            Console.Write("Ingrese su salario mensual: ");
            decimal salario = decimal.Parse(Console.ReadLine());
            decimal impuesto = 0;
            if (salario < 10000) impuesto = 0;
            else if (salario <= 30000) impuesto = salario * 0.10m;
            else impuesto = salario * 0.20m;
            Console.WriteLine($"Impuesto aplicado: {impuesto:C}");
        }

        static void ClasificacionNumeros()
        {
            Console.Write("Ingrese el primer número: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el segundo número: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el tercer número: ");
            int c = int.Parse(Console.ReadLine());
            if (a == 0 || b == 0 || c == 0) Console.WriteLine("Hay ceros");
            else if (a > 0 && b > 0 && c > 0) Console.WriteLine("Todos positivos");
            else if (a < 0 && b < 0 && c < 0) Console.WriteLine("Todos negativos");
            else Console.WriteLine("Mixtos");
        }

        static void VerificacionAnioBisiesto()
        {
            Console.Write("Ingrese un año: ");
            int año = int.Parse(Console.ReadLine());
            bool bisiesto = (año % 4 == 0 && año % 100 != 0) || (año % 400 == 0);
            Console.WriteLine(bisiesto ? "Es bisiesto" : "No es bisiesto");
        }

        static void ConversionCalificaciones()
        {
            Console.Write("Ingrese la calificación (0-100): ");
            int nota = int.Parse(Console.ReadLine());
            char letra;
            if (nota >= 90) letra = 'A';
            else if (nota >= 80) letra = 'B';
            else if (nota >= 70) letra = 'C';
            else if (nota >= 60) letra = 'D';
            else letra = 'F';
            Console.WriteLine($"Calificación: {letra}");
        }

        static void ComparacionLongitudes()
        {
            Console.Write("Lado A: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Lado B: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Lado C: ");
            int c = int.Parse(Console.ReadLine());

            if (a + b > c && a + c > b && b + c > a)
            {
                Console.WriteLine("Puede formar un triángulo");
            }
            else
            {
                Console.WriteLine("No puede formar un triángulo");
            }
        }

        static void CalculadoraDescuentos()
        {
            Console.Write("Ingrese el precio del producto: ");
            decimal precio = decimal.Parse(Console.ReadLine());

            decimal descuento = 0;

            if (precio >= 100)
                descuento = precio * 0.10m;
            else if (precio >= 50)
                descuento = precio * 0.05m;

            decimal total = precio - descuento;
            Console.WriteLine($"Descuento: {descuento:C}, Total a pagar: {total:C}");
        }

        static void TipoTriangulo()
        {
            Console.Write("Lado A: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Lado B: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Lado C: ");
            int c = int.Parse(Console.ReadLine());

            if (a == b && b == c)
                Console.WriteLine("Triángulo equilátero");
            else if (a == b || b == c || a == c)
                Console.WriteLine("Triángulo isósceles");
            else
                Console.WriteLine("Triángulo escaleno");
        }

        static void EvaluacionTemperatura()
        {
            Console.Write("Ingrese la temperatura en °C: ");
            int temp = int.Parse(Console.ReadLine());

            if (temp < 0)
                Console.WriteLine("Hace mucho frío");
            else if (temp <= 20)
                Console.WriteLine("Clima fresco");
            else if (temp <= 30)
                Console.WriteLine("Clima agradable");
            else
                Console.WriteLine("Hace mucho calor");
        }

        static void ConversionHorasTurnos()
        {
            Console.Write("Ingrese la hora (0-23): ");
            int hora = int.Parse(Console.ReadLine());

            if (hora >= 6 && hora <= 11)
                Console.WriteLine("Mañana");
            else if (hora >= 12 && hora <= 17)
                Console.WriteLine("Tarde");
            else if (hora >= 18 && hora <= 23)
                Console.WriteLine("Noche");
            else if (hora >= 0 && hora <= 5)
                Console.WriteLine("Madrugada");
            else
                Console.WriteLine("Hora inválida");
        }

        static void ClasificacionIMC()
        {
            Console.Write("Ingrese su peso en kg: ");
            double peso = double.Parse(Console.ReadLine());
            Console.Write("Ingrese su altura en metros: ");
            double altura = double.Parse(Console.ReadLine());

            double imc = peso / (altura * altura);
            Console.WriteLine($"IMC: {imc:F2}");

            if (imc < 18.5)
                Console.WriteLine("Bajo peso");
            else if (imc < 25)
                Console.WriteLine("Normal");
            else if (imc < 30)
                Console.WriteLine("Sobrepeso");
            else
                Console.WriteLine("Obesidad");
        }
    }
}


