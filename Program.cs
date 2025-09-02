// See https://aka.ms/new-console-template for more information

(int, string, string, decimal) tupla = (1, "Giancarlo", "Massaccesi", 1.77M); //Definindo uma Tupla
ValueTuple<int, string, string, decimal> outroExemploTupla = (2, "João", "Souza", 1.80M); // outro exemplo para definir tuplas
var outroExemploTuplaCreate = Tuple.Create(3, "Nikki", "Alves", 1.70M); // outra variação para definição de tuplas já indentificando a tipagem
(int Id, string Nome, string Sobrenome, decimal Altura) tupla2 = (4, "Gian", "Massa", 1.77M); // mais outra forma de definir dupla e a mais recomendada

Console.WriteLine($"ID: {tupla.Item1}");
Console.WriteLine($"Nome: {tupla.Item2}");
Console.WriteLine($"Sobrenome: {tupla.Item3}");
Console.WriteLine($"Altura: {tupla.Item4}");
Console.WriteLine("\n");
Console.WriteLine($"ID: {outroExemploTupla.Item1}");
Console.WriteLine($"Nome: {outroExemploTupla.Item2}");
Console.WriteLine($"Sobrenome: {outroExemploTupla.Item3}");
Console.WriteLine($"Altura: {outroExemploTupla.Item4}");
Console.WriteLine("\n");
Console.WriteLine($"ID: {outroExemploTuplaCreate.Item1}");
Console.WriteLine($"Nome: {outroExemploTuplaCreate.Item2}");
Console.WriteLine($"Sobrenome: {outroExemploTuplaCreate.Item3}");
Console.WriteLine($"Altura: {outroExemploTuplaCreate.Item4}");
Console.WriteLine("\n");
Console.WriteLine($"Id: {tupla2.Id}");
Console.WriteLine($"Nome: {tupla2.Nome}");
Console.WriteLine($"Sobrenome: {tupla2.Sobrenome}");
Console.WriteLine($"Altura: {tupla2.Altura}");