using CadastroClientes.Classes;

Console.WriteLine("=== Cadastro de clientes ===");

Cliente cliente;

bool runCadastro = true;
int id;

List<Cliente> clientes = new List<Cliente>();

try
{
    while (runCadastro)
    {
        Console.WriteLine("Selecione uma operação");
        Console.WriteLine("1. Cadastrar cliente");
        Console.WriteLine("2. Listar clientes");
        Console.WriteLine("3. Selecionar cliente");
        Console.WriteLine("4. Atualizar cliente");
        Console.WriteLine("5. Deletar cliente");
        Console.WriteLine("6. Encerrar aplicação");
        Console.Write("Insira a opcão: ");
        int opcao = int.Parse(Console.ReadLine());

        switch (opcao)
        {
            case 1:
                Console.WriteLine("\nCadastro\n");
                cliente = new();
                Console.Write("Nome: ");
                cliente.Nome = Console.ReadLine();
                Console.Write("Idade: ");
                cliente.Idade = int.Parse(Console.ReadLine());
                Console.Write("E-mail: ");
                cliente.Email = Console.ReadLine();
                cliente.CadastrarCliente(ref clientes);
                Console.WriteLine("Cliente inserido com sucesso");
                break;
            case 2:
                Console.WriteLine("\nListar Clientes\n");
                Cliente.ListarClientes(clientes);
                Console.WriteLine("=================\n");
                break;
            case 3:
                Console.WriteLine("\nSelecionar Cliente por ID\n");
                Console.Write("Digite o ID: ");
                id = int.Parse(Console.ReadLine());
                Cliente.SelecionarCliente(id, clientes);
                break;
            case 4:
                Console.WriteLine("\nAtualizar cliente\n");
                cliente = new();
                Console.Write("Digite o ID: ");
                id = int.Parse(Console.ReadLine());
                Console.Write("Nome: ");
                cliente.Nome = Console.ReadLine();
                Console.Write("Idade: ");
                cliente.Idade = int.Parse(Console.ReadLine());
                Console.Write("E-mail: ");
                cliente.Email = Console.ReadLine();
                cliente.AtualizarCliente(id, ref clientes);
                break;
            case 5:
                Console.WriteLine("\nDeletar cliente\n");
                Console.Write("Digite o ID: ");
                id = int.Parse(Console.ReadLine());
                Cliente.DeletarCliente(id, ref clientes);
                break;
            case 6:
                Console.WriteLine("Saindo. Até logo");
                runCadastro = false;
                break;
            default:
                Console.WriteLine("Opção inválida\n");
                break;
        }
    }
}
catch (Exception e)
{
    Console.WriteLine($"Houve um erro durante a execução do programa: {e.Message}");
}

