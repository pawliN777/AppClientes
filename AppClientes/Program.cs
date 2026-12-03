using AppClientes.Entidades;

Console.WriteLine("AppClientes");
Console.WriteLine("Insira os dados do cliente: ");

var cliente = new Cliente();

Console.Write("Informe o nome do cliente | ");
cliente.Nome = Console.ReadLine() ?? string.Empty;

Console.Write("Informe o email           | ");
cliente.Email = Console.ReadLine() ?? string.Empty;

Console.Write("Informe o CPF             | ");
cliente.Cpf = Console.ReadLine() ?? string.Empty;

Console.Write("Informe o Telefone        | ");
cliente.Telefone = Console.ReadLine() ?? string.Empty;

Console.WriteLine("\nDados do cliente:");
Console.WriteLine($"\tID          | {cliente.Id}");
Console.WriteLine($"\tNome        | {cliente.Nome}");
Console.WriteLine($"\tEmail       | {cliente.Email}");
Console.WriteLine($"\tCpf         | {cliente.Cpf}");
Console.WriteLine($"\tTelefone    | {cliente.Telefone}");
Console.WriteLine($"\tData e Hora | {cliente.DataHoraCadastro}");

Console.Write("\nDeseja cadastrar esse cliente? (S/N): ");
var opcao = Console.ReadLine();

if (string.Equals(opcao, "S", StringComparison.OrdinalIgnoreCase))
{
    cliente.SalvarDados();

    Console.WriteLine("\nOs dados foram salvos.");
}

Console.WriteLine("\nFim do programa. Aperte qualquer tecla para fechar...");
Console.ReadKey();