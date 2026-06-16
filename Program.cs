using LojaConsole.Src.Services;

ProdutoService produtoService = new ProdutoService();

int opcao;

do
{
    Console.Clear();

    Console.WriteLine("=== SISTEMA DE PRODUTOS ===");
    Console.WriteLine("1 - Listar produtos");
    Console.WriteLine("2 - Cadastrar produto");
    Console.WriteLine("3 - Buscar produto por Id");
    Console.WriteLine("4 - Editar produto");
    Console.WriteLine("5 - Remover produto");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");

    bool opcaoValida = int.TryParse(Console.ReadLine(), out opcao);

    Console.Clear();

    if (!opcaoValida)
    {
        Console.WriteLine("Opção inválida. Digite apenas números.");
    }
    else
    {
        switch (opcao)
        {
            case 1:
                produtoService.ListarProdutos();
                break;

            case 2:
                produtoService.CadastrarProduto();
                break;

            case 3:
                produtoService.BuscarProdutoPorId();
                break;

            case 4:
                produtoService.EditarProduto();
                break;

            case 5:
                produtoService.RemoverProduto();
                break;

            case 0:
                Console.WriteLine("Saindo do sistema...");
                break;

            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }

    if (opcao != 0)
    {
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

} while (opcao != 0);