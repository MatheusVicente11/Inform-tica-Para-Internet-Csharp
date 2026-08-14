//Exercício 1 - verificação de idade
int idade;

Console.WriteLine("Digite sua idade: ");
idade = Convert.ToInt16(Console.ReadLine());

if (idade >= 16)
{
    Console.WriteLine($"Você pode Votar!!!");
}
else
{
    Console.WriteLine("Você não pode votar!!!");
}