//Exercício 2 - Nome e ano de nascimento
string nome;
int anoAtual = 2026;


Console.WriteLine("Digite seu nome: ");
nome = Console.ReadLine();

Console.WriteLine("Digite seu ano de nascimento :");
try
{
    int anoNasc = Convert.ToInt32(Console.ReadLine());
    if (anoNasc > anoAtual)
    {
        Console.WriteLine("Erro: o ano de nascimento não pode ser maior que o ano atual.");
    } else
    {
        int idade = anoAtual - anoNasc;
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Idade: Você tem {idade} anos");
    }
}
catch(FormatException)
{
    Console.WriteLine("Erro: digite um ano válido.");
}



