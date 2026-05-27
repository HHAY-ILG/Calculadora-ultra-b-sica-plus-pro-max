//Pedimos números
Console.Write("Ingrese el primer número: ");//Aquí se pedirá al usuario que ingrese el primer número a trabajar.
double num1 = Convert.ToDouble(Console.ReadLine());//Le damos nombre a la variable y procedemos a aplicar double para decimales y y Convert.ToDouble para convertir el texto que se ingresa a decimal.

Console.Write("Ingrese el segundo número: ");//Aquí se pide el segundo número.
double num2 = Convert.ToDouble(Console.ReadLine());//Aquí se hace lo mismo que con la primera variable.

//Aquí agarramos y aplicamos double en las operaciones para que podamos obtener decimales.
double suma = num1 + num2;
double resta = num1 - num2;
double multiplicacion = num1 * num2;
double division = num1 / num2;

double raiz1 = Math.Sqrt(num1);
double raiz2 = Math.Sqrt(num2);

//Aquí imprimimos el resultado.

Console.WriteLine("Suma: " + suma);
Console.WriteLine("Resta: " + resta);
Console.WriteLine("Multiplicación: " + multiplicacion);
Console.WriteLine("División: " + division);

Console.WriteLine("Raíz cuadrada del primer número: " + raiz1);
Console.WriteLine("Raíz cuadrada del segundo número: " + raiz2);