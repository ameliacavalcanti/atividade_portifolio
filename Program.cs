using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;

namespace atividade_portifolio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Sistema de Cadastro de Produtos===");

            Dictionary<string, double> produtos = new Dictionary<string, double>();
            string opcaoCadastro;


            do
            {
                Console.Write("Digite o nome do produto: ");
                string nomeProduto = Console.ReadLine();
                double precoProduto;

                while (true)
                {
                    Console.Write("Digite o preço do produto: R$ ");
                    bool precoValido = double.TryParse(Console.ReadLine(), out precoProduto);
                    if (precoValido && precoProduto > 0)
                        break;
                    Console.WriteLine("Preço inválido. Tente novamente.");
                }

                produtos[nomeProduto] = precoProduto;
                Console.WriteLine("Deseja cadstrar outro produto? (S/N)");
                opcaoCadastro = Console.ReadLine().ToUpper();

            } while (opcaoCadastro == "S");

            Dictionary<string, int> pedido = new Dictionary<string, int>();
            int opcao;


            do
            {
                Console.WriteLine("\n--------Menu de produtos--------");
                int i = 1;
                List<string> produtoNomes = new List<string>();
                foreach (var produto in produtos)
                {
                    Console.WriteLine($"{i}. {produto.Key} - R$ {produto.Value:F2}");
                    produtoNomes.Add(produto.Key);
                    i++;
                }
                Console.WriteLine("0. Finalizar pedido");
                Console.WriteLine("Selecione o número do produto que deseja adicionar ao pedido: ");

                bool opcaoValida = int.TryParse(Console.ReadLine(), out opcao);
                if (!opcaoValida || opcao < 0 || opcao > produtos.Count)
                {
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    continue;
                }

                if (opcao == 0)
                    break;

                string produtoSelecionado = produtoNomes[opcao - 1];
                int quantidade;
                while (true)
                {
                    Console.WriteLine($"Digite a quantidade de {produtoSelecionado} que deseja adicionar ao pedido: ");
                    bool quantidadeValida = int.TryParse(Console.ReadLine(), out quantidade);
                    if (quantidadeValida && quantidade > 0)
                        break;
                    Console.WriteLine("Quantidade inválida. Tente novamente.");
                }

                if (pedido.ContainsKey(produtoSelecionado))
                    pedido[produtoSelecionado] += quantidade;
                else
                    pedido[produtoSelecionado] = quantidade;

                Console.WriteLine($"{quantidade} unidade(s) de {produtoSelecionado} adicionada(s) ao pedido.");
            } while (true);

            Console.WriteLine("\n--------Resumo do Pedido--------");
            double totalPedido = 0;
            foreach (var item in pedido)
            {
                double subtotal = produtos[item.Key] * item.Value;
                Console.WriteLine($"{item.Key} - Quantidade: {item.Value} - Preço Unitário: R$ {produtos[item.Key]:F2} - Subtotal: R$ {subtotal:F2}");
                totalPedido += subtotal;
            }

            Console.WriteLine($"Total do Pedido: R$ {totalPedido:F2}");
            Console.WriteLine("Obrigado pelo pedido! Volte sempre!");

        }
    }
}
