using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int, string> produtos = new Dictionary<int, string>();
        int opcao;

        do
        {
            Console.WriteLine("\n--- Catálogo de Produtos ---");
            Console.WriteLine("1 - Adicionar produto");
            Console.WriteLine("2 - Buscar produto pelo código");
            Console.WriteLine("3 - Listar todos os produtos");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    AdicionarProduto(produtos);
                    break;
                case 2:
                    BuscarProduto(produtos);
                    break;
                case 3:
                    ListarProdutos(produtos);
                    break;
                case 4:
                    Console.WriteLine("Saindo...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 4);
    }


    static void AdicionarProduto(Dictionary<int, string> produtos)
    {
        Console.Write("Digite o código do produto: ");
        int codigo;

        if (!int.TryParse(Console.ReadLine(), out codigo))
        {
            Console.WriteLine("Código inválido!");
            return;
        }

        if (produtos.ContainsKey(codigo))
        {
            Console.WriteLine("⚠ Este código já está cadastrado!");
            return;
        }

        Console.Write("Digite o nome do produto: ");
        string nome = Console.ReadLine();

        produtos.Add(codigo, nome);
        Console.WriteLine("✅ Produto adicionado com sucesso!");
    }


    static void BuscarProduto(Dictionary<int, string> produtos)
    {
        Console.Write("Digite o código do produto que deseja buscar: ");
        int codigo;

        if (!int.TryParse(Console.ReadLine(), out codigo))
        {
            Console.WriteLine("Código inválido!");
            return;
        }

        if (produtos.TryGetValue(codigo, out string nome))
        {
            Console.WriteLine($"Produto encontrado: {nome}");
        }
        else
        {
            Console.WriteLine("Produto não encontrado!");
        }
    }


    static void ListarProdutos(Dictionary<int, string> produtos)
    {
        if (produtos.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado!");
            return;
        }

        Console.WriteLine("\n--- Lista de Produtos ---");
        foreach (var item in produtos)
        {
            Console.WriteLine($"Código: {item.Key} - Nome: {item.Value}");
        }
    }
}
