using LojaConsole.Src.Models;
using LojaConsole.Src.Repositories;

namespace LojaConsole.Src.Services
{
    public class ProdutoService
    {
        private readonly ProdutoRepository _produtoRepository;

        public ProdutoService()
        {
            _produtoRepository = new ProdutoRepository();
        }

        public void ListarProdutos()
        {
            List<Produto> produtos = _produtoRepository.Listar();

            if (produtos.Count == 0)
            {
                Console.WriteLine("Nenhum produto cadastrado.");
                return;
            }

            Console.WriteLine("=== LISTA DE PRODUTOS ===");

            foreach (Produto produto in produtos)
            {
                ExibirProduto(produto);
                Console.WriteLine("-------------------------");
            }
        }

        public void CadastrarProduto()
        {
            Produto produto = new Produto();

            Console.Write("Digite o nome do produto: ");
            produto.Nome = Console.ReadLine() ?? string.Empty;

            produto.Preco = LerDecimal("Digite o preço do produto: ");

            produto.Estoque = LerInteiro("Digite o estoque do produto: ");

            _produtoRepository.Inserir(produto);

            Console.WriteLine("Produto cadastrado com sucesso!");
        }

        public void BuscarProdutoPorId()
        {
            int id = LerInteiro("Digite o Id do produto: ");

            Produto? produto = _produtoRepository.BuscarPorId(id);

            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado.");
                return;
            }

            Console.WriteLine("=== PRODUTO ENCONTRADO ===");
            ExibirProduto(produto);
        }

        public void EditarProduto()
        {
            int id = LerInteiro("Digite o Id do produto que deseja editar: ");

            Produto? produtoExistente = _produtoRepository.BuscarPorId(id);

            if (produtoExistente == null)
            {
                Console.WriteLine("Produto não encontrado.");
                return;
            }

            Console.WriteLine("Produto atual:");
            ExibirProduto(produtoExistente);
            Console.WriteLine();

            Produto produto = new Produto();

            produto.Id = id;

            Console.Write("Digite o novo nome do produto: ");
            produto.Nome = Console.ReadLine() ?? string.Empty;

            produto.Preco = LerDecimal("Digite o novo preço do produto: ");

            produto.Estoque = LerInteiro("Digite o novo estoque do produto: ");

            _produtoRepository.Editar(produto);

            Console.WriteLine("Produto editado com sucesso!");
        }

        public void RemoverProduto()
        {
            int id = LerInteiro("Digite o Id do produto que deseja remover: ");

            Produto? produto = _produtoRepository.BuscarPorId(id);

            if (produto == null)
            {
                Console.WriteLine("Produto não encontrado.");
                return;
            }

            Console.WriteLine("Produto encontrado:");
            ExibirProduto(produto);

            Console.Write("Tem certeza que deseja remover? (s/n): ");
            string resposta = Console.ReadLine() ?? "n";

            if (resposta.ToLower() != "s")
            {
                Console.WriteLine("Operação cancelada.");
                return;
            }

            _produtoRepository.Remover(id);

            Console.WriteLine("Produto removido com sucesso!");
        }

        private int LerInteiro(string mensagem)
        {
            int valor;

            while (true)
            {
                Console.Write(mensagem);
                bool numeroValido = int.TryParse(Console.ReadLine(), out valor);

                if (numeroValido)
                {
                    return valor;
                }

                Console.WriteLine("Valor inválido. Digite um número inteiro.");
            }
        }

        private decimal LerDecimal(string mensagem)
        {
            decimal valor;

            while (true)
            {
                Console.Write(mensagem);
                bool numeroValido = decimal.TryParse(Console.ReadLine(), out valor);

                if (numeroValido)
                {
                    return valor;
                }

                Console.WriteLine("Valor inválido. Digite um número decimal.");
            }
        }

        private void ExibirProduto(Produto produto)
        {
            Console.WriteLine($"Id: {produto.Id}");
            Console.WriteLine($"Nome: {produto.Nome}");
            Console.WriteLine($"Preço: R$ {produto.Preco:F2}");
            Console.WriteLine($"Estoque: {produto.Estoque}");
        }
    }
}