using System.Runtime.CompilerServices;

namespace CadastroClientes.Classes
{
    public class Cliente : Pessoa
    {
        public int Id { get; private set; }
        public string? Email { get; set; }

        public void AtualizarCliente(int id, ref List<Cliente> clientes)
        {
            Cliente cliente = clientes.Find(cliente => cliente.Id == id);
            if (cliente != null)
            {

                int index = clientes.FindIndex(cliente => cliente.Id == id);

                clientes[index].Nome = this.Nome;
                clientes[index].Idade = this.Idade;
                clientes[index].Email = this.Email;

                Console.WriteLine("Cliente atualizado com sucesso\n");
                Console.WriteLine($"ID: {cliente.Id}");
                Console.WriteLine($"Nome: {this.Nome}");
                Console.WriteLine($"Idade: {this.Idade}");
                Console.WriteLine($"E-mail: {this.Email}");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Nenhum cliente encontrado\n");
            }
        }

        public void CadastrarCliente(ref List<Cliente> clientes)
        {
            int id = clientes.Count + 1;
            Id = id;

            clientes.Add(new Cliente
            {
                Id = this.Id,
                Nome = this.Nome,
                Idade = this.Idade,
                Email = this.Email.ToLower()
            });
            Console.WriteLine("Cliente cadastrado com sucesso\n");
            Console.WriteLine($"ID: {this.Id}");
            Console.WriteLine($"Nome: {this.Nome}");
            Console.WriteLine($"Idade: {this.Idade}");
            Console.WriteLine($"E-mail: {this.Email}");
        }

        public static void DeletarCliente(int id, ref List<Cliente> clientes)
        {
            Cliente cliente = clientes.Find(cliente => cliente.Id == id);
            if (cliente != null)
            {
                Console.WriteLine("Cliente selecionado:");
                Console.WriteLine($"ID: {cliente.Id}");
                Console.WriteLine($"Nome: {cliente.Nome}");
                Console.WriteLine($"Idade: {cliente.Idade}");
                Console.WriteLine($"E-mail: {cliente.Email}");

                clientes.Remove(cliente);

                Console.WriteLine("Cliente deletado com sucesso\n");
            }
            else
            {
                Console.WriteLine("Nenhum cliente encontrado\n");
            }
        }

        public static void ListarClientes(List<Cliente> clientes)
        {

            foreach (var cliente in clientes)
            {
                Console.WriteLine("=================");
                Console.WriteLine($"ID: {cliente.Id}");
                Console.WriteLine($"Nome: {cliente.Nome}");
                Console.WriteLine($"Idade: {cliente.Idade}");
                Console.WriteLine($"E-mail: {cliente.Email}");
            }
        }

        public static void SelecionarCliente(int id, List<Cliente> clientes)
        {
            Cliente cliente = clientes.Find(cliente => cliente.Id == id);
            if (cliente != null)
            {
                Console.WriteLine("Cliente selecionado:");
                Console.WriteLine($"ID: {cliente.Id}");
                Console.WriteLine($"Nome: {cliente.Nome}");
                Console.WriteLine($"Idade: {cliente.Idade}");
                Console.WriteLine($"E-mail: {cliente.Email}");
            }
            else
            {
                Console.WriteLine("Nenhum cliente encontrado\n");
            }

        }
    }
}