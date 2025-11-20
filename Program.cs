using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, string> produtos = new Dictionary<string, string>();
        int opcao = 0;

        while (opcao != 3)
        {
            Console.Clear();
            Console.WriteLine("1 - Cadastrar produto");
            Console.WriteLine("2 - Buscar produto");
            Console.WriteLine("3 - Sair");
            Console.Write("Escolha: ");
            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                Console.Write("Informe o código de rastreio: ");
                string codRastreio = Console.ReadLine();

                Console.Write("Informe o código de barras: ");
                string codBarras = Console.ReadLine();

                if (!produtos.ContainsKey(codRastreio))
                {
                    produtos.Add(codRastreio, codBarras);
                    Console.WriteLine("Produto cadastrado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Já existe um produto com esse código de rastreio!");
                }

                Console.ReadKey();
            }
            else if (opcao == 2)
            {
                Console.Write("Informe o código de rastreio para buscar: ");
                string codRastreio = Console.ReadLine();

                if (produtos.TryGetValue(codRastreio, out string codBarras))
                {
                    Console.WriteLine($"Produto encontrado: Código de barras = {codBarras}");
                }
                else
                {
                    Console.WriteLine("Produto não encontrado!");
                }

                Console.ReadKey();
            }
        }
    }
}
