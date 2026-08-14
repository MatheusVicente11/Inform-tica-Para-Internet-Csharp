// Exercício 3 - Entrada em evento

Console.WriteLine("Digite sua idade:");
int idade = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Digite seu sexo (M/F):");
string sexo = Console.ReadLine().ToUpper();

Console.WriteLine("Você tem convite VIP? (S/N):");
string conviteVIP = Console.ReadLine().ToUpper();

bool entradaPermitida = idade >= 18 || (sexo == "F" && conviteVIP == "S");

if (entradaPermitida)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Entrada permitida!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Entrada não permitida!");
}

Console.ResetColor();