using Ajedrez.Backend;

var tablero = new TableroAjedrez();

string pruebaOficial = "B7,C5,E2,H7,G5,F6";

Console.WriteLine("=== EJECUCIÓN AUTOMÁTICA: EJERCICIO 37 ===");
Console.WriteLine($"Ubicación de los caballos: {pruebaOficial}\n");

tablero.AnalizarConflictos(pruebaOficial);

Console.WriteLine("\n=== FIN DE LA PRUEBA ===");