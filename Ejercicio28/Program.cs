using System;

var analizador = new ConstructorViga();

var pruebas = new List<string> { "%", "%=*", "#====*=============*==", "&====*=============*======*=====*====", "&=====**=====**=====!=" };

foreach (var p in pruebas)
{
    Console.WriteLine($"Viga: {p}");
    analizador.Evaluar(p);
}
