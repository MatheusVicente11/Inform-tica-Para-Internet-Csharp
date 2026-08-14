Console.WriteLine("== Lanchonete ===");
Console.WriteLine("1 - Hambúrguer");
Console.WriteLine("2 - Pizza");
Console.WriteLine("3 - Cachorro-Quente");
Console.WriteLine("4 - Salada");

Console.WriteLine("Escolha uma opção: ");
int opcao = int.Parse(Console.ReadLine());

switch (opcao)
{
    case 1:
        Console.WriteLine("Você escolheu Hambúrguer");
        break;
    case 2:
        Console.WriteLine("Você escolheu Pizza");
        break;
    case 3:
        Console.WriteLine("Você escolhey Cachorro-Quente");
        break;
    case 4:
        Console.WriteLine("Você escolheu Salada");
        break;

    default:
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Opção inválida");
        break;

}
