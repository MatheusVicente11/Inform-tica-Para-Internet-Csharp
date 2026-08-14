
Console.WriteLine("Digite a temperatura: ");
try
{
    double temperatura = double.Parse(Console.ReadLine());

    if (temperatura < 15)
    {
        Console.WriteLine("Está frio na sua região");
    }
    else if (temperatura > 30)
    {
        Console.WriteLine("Está agradável na sua região");
    }
    else
    {
        Console.WriteLine("Está quente");
    }
}
catch (FormatException)
{
    Console.WriteLine("Erro: Digite uma temperatura válida");
}
