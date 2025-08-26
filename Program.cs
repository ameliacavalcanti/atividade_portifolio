namespace atividade_portifolio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao;
            double total = 0;

            Dictionary<string,(double preco, int quantidade)> bebidas = new Dictionary<string, (double, int)>()

            {
                {"Coca-Cola", (5.00, 0)},
                {"Café", (4.50, 0)},
                {"Suco", (6.00, 0)},
                {"Água Mineral", (3.00, 0)},
                {"Chá Gelado", (4.00, 0) }
            };

            do {
                Console.WriteLine("\n-----Menu de Bebidas-------");
                Console.WriteLine("1 - Coca-Cola     (R$ 5,00)");
                Console.WriteLine("2 - Café          (R$ 4,50)");
                Console.WriteLine("3 - Suco          (R$6,00)");
                Console.WriteLine("4 - Água Mineral  (R$3,00)");
                Console.WriteLine("5 - Chá Gelado    (R$4,00)");
                Console.WriteLine("0 - Finalizar Pedido");
                Console.WriteLine("Escolha uma opção: ");

                bool valido = int.TryParse(Console.ReadLine(), out opcao);

                if (!valido)
                {
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    continue;
                }

                switch (
                    opcao)
                {
                    case 1:
                        bebidas["Coca-Cola"] = (bebidas["Coca-Cola"].preco, bebidas["Coca-Cola"].quantidade + 1);
                        total += bebidas["Coca-Cola"].preco;
                        Console.WriteLine("\nCoca-Cola adicionada ao pedido.");
                        break;
                    case 2:
                        bebidas["Café"] = (bebidas["Café"].preco, bebidas["Café"].quantidade + 1);
                        total += bebidas["Café"].preco;
                        Console.WriteLine("\nCafé adicionado ao pedido.");
                        break;
                    case 3:
                        bebidas["Suco"] = (bebidas["Suco"].preco, bebidas["Suco"].quantidade + 1);
                        total += bebidas["Suco"].preco;
                        Console.WriteLine("\nSuco adicionado ao pedido.");
                        break;
                    case 4:
                        bebidas["Água Mineral"] = (bebidas["Água Mineral"].preco, bebidas["Água Mineral"].quantidade + 1);
                        total += bebidas["Água Mineral"].preco;
                        Console.WriteLine("\nÁgua Mineral adicionada ao pedido.");
                        break;
                    case 5:
                        bebidas["Chá Gelado"] = (bebidas["Chá Gelado"].preco, bebidas["Chá Gelado"].quantidade + 1);
                        total += bebidas["Chá Gelado"].preco;
                        Console.WriteLine("\nChá Gelado adicionado ao pedido.");
                        break;
                    case 0:
                        Console.WriteLine("\nFinalizando pedido...");
                        break;
                    default:
                        Console.WriteLine("\nOpção inválida. Tente novamente.");
                        break;
                }
                } while (opcao != 0);

            Console.WriteLine("\n------Resumo do Pedido--------");
            foreach (var bebida in bebidas)
            {
                if (bebida.Value.quantidade > 0)
                {
                    Console.WriteLine($"{bebida.Key}: {bebida.Value.quantidade} x R$ {bebida.Value.preco} = R$ {bebida.Value.preco * bebida.Value.quantidade}");
                }
            }

            Console.WriteLine($"\nTotal a pagar: R$ {total}");
            Console.WriteLine("\nObrigado pelo pedido! Volte sempre.");

        }
    }
}
