int numero = 5;
Console.WriteLine("Valor inicial: " + numero);
numero++;// Incremento lo aumenta en 1
Console.WriteLine("Después del incremento (numero++): " + numero);
++numero; // Incremento lo aumenta en 1 no importa si es prefijo o sufijo
Console.WriteLine("Después del incremento (numero++): " + numero);

int valor = 10;
int valor2= ++valor; // Primero incrementa y luego asigna
Console.WriteLine("Valor original asignado a valor2 (valor++): " + valor2);

int decremento = 8;
decremento--;// Decremento lo disminuye en 1
Console.WriteLine("Después del decremento (decremento--): " + decremento);

int masoigual = 15;
masoigual += 5; // 
Console.WriteLine("Después del operador de asignación compuesto (masoigual += 5): " + masoigual);

int multiplicacion = 4;
multiplicacion *= 3; // Equivalente a multiplicacion = multiplicacion * 3
Console.WriteLine("Después del operador de asignación compuesto (multiplicacion *= 3): " + multiplicacion);
Console.ReadKey();