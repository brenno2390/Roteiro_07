using System;
using System.Collections.Generic;

List<string> shoppingList = new();

Console.WriteLine("Lista de Compras");
Console.WriteLine("Comandos: adicionar, excluir, listar e sair");
Console.WriteLine();

while (true)
{
    Console.Write("Comando: ");
    var command = (Console.ReadLine() ?? string.Empty).Trim();

    if (string.IsNullOrEmpty(command))
        continue;

    command = command.ToLowerInvariant();

    if (command == "sair" || command == "s")
        break;

    if (command == "listar" || command == "l")
    {
        if (shoppingList.Count == 0)
        {
            Console.WriteLine("A lista está vazia.");
        }
        else
        {
            Console.WriteLine("Itens na lista de compras:");
            for (int i = 0; i < shoppingList.Count; i++)
                Console.WriteLine($"{i + 1}. {shoppingList[i]}");
        }
        Console.WriteLine();
        continue;
    }

    if (command == "adicionar" || command == "a")
    {
        Console.Write("Nome do item: ");
        var item = (Console.ReadLine() ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(item))
        {
            Console.WriteLine("Item vazio. Nenhum item adicionado.");
        }
        else
        {
            shoppingList.Add(item);
            Console.WriteLine($"'{item}' adicionado à lista.");
        }
        Console.WriteLine();
        continue;

    }
    if (command == "excluir" || command == "e")
    {
        Console.Write("Número do item a excluir: ");
        var input = (Console.ReadLine() ?? string.Empty).Trim();
        if (int.TryParse(input, out int index) && index >= 1 && index <= shoppingList.Count)
        {
            var removedItem = shoppingList[index - 1];
            shoppingList.RemoveAt(index - 1);
            Console.WriteLine($"'{removedItem}' removido da lista.");
        }
        else
        {
            Console.WriteLine("Índice inválido. Nenhum item removido.");
        }
        Console.WriteLine();
        continue;
    }

    // If user typed a non-command, treat it as an item name to add (convenience)
    shoppingList.Add(command);
    Console.WriteLine($"'{command}' adicionado à lista (atalho).");
    Console.WriteLine();
}

Console.WriteLine("Encerrando. Lista final:");
if (shoppingList.Count == 0)
    Console.WriteLine(" - (vazia)");
else
    for (int i = 0; i < shoppingList.Count; i++)
        Console.WriteLine($"{i + 1}. {shoppingList[i]}");
