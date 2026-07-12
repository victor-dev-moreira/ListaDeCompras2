using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloCategorias;

namespace ListaDeCompras.ConsoleApp.ModuloProduto;

public class TelaProduto : TelaBase<Produto>, ITelaOpcoes, ITelaCrud
{
    public readonly RepositorioProduto repositorioProduto;
    public readonly RepositorioCategoria repositorioCategoria;
    public TelaProduto(RepositorioProduto repositorioProduto,
    RepositorioCategoria repositorioCategoria) : base("Produto", repositorioProduto)
    {
        this.repositorioProduto = repositorioProduto;
        this.repositorioCategoria = repositorioCategoria;
    }

    public override void Visualizar(bool deveExibirCabecalho)
    {
        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Visualização de Produto");
            Console.WriteLine("---------------------------------");
        }

        Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -20} | {4, -20}",
            "Id", "Nome", "Categoria", "Unidade Medida", "Preco Aproximado"
        );

        List<Produto> registros = repositorioProduto.SelecionarTodos();

        foreach (Produto p in registros)
        {
            Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -20} | {4, -20}",
            p.Id,
            p.Nome,
            p.Categoria.Nome,
            string.Join(" ", p.ValorUnidadeMedida, p.UnidadeMedida),
            p.PrecoAproximado
            );
        }

        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Pressione enter para prosseguir...");
            Console.ReadLine();
        }
    }
    protected override Produto ObterDadosCadastrais()
    {
        Console.Write("Digite o nome do produto: ");
        string? nomeProduto = Console.ReadLine();

        Console.WriteLine(
                    "{0, -6} | {1, -20} | {2, -10}",
                    "Id", "Nome", "Cor"
                );

        List<Categoria> registros = repositorioCategoria.SelecionarTodos();

        foreach (Categoria c in registros)
        {
            Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -10}",
            c.Id, c.Nome, c.Cor
            );
        }

        Console.Write("Digite o ID da categoria: ");
        int idSelecionado = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor da Unidade De Medida: ");
        int valorUnidadeMedida = int.Parse(Console.ReadLine());

        Categoria categoriaSelecionada = repositorioCategoria.SelecionarPorId(idSelecionado);

        Console.WriteLine("Qual unidade de medida?");
        Console.WriteLine("1 - Kg");
        Console.WriteLine("2 - Un");
        Console.WriteLine("3 - L");
        Console.WriteLine("4 - Caixa");
        Console.WriteLine("5 - Ml");
        string unidadeMedidaSelecionada = Console.ReadLine();

        UnidadeMedidaProduto unidadeMedida;

        switch (unidadeMedidaSelecionada)
        {
            case "1":
                unidadeMedida = UnidadeMedidaProduto.Kg;
                break;
            case "2":
                unidadeMedida = UnidadeMedidaProduto.Un;
                break;
            case "3":
                unidadeMedida = UnidadeMedidaProduto.L;
                break;
            case "4":
                unidadeMedida = UnidadeMedidaProduto.Caixa;
                break;
            case "5":
                unidadeMedida = UnidadeMedidaProduto.Ml;
                break;
            default:
                unidadeMedida = UnidadeMedidaProduto.Un;
                break;
        }

        Console.Write("Qual preco aproximado do produto? ");
        decimal precoAproximado = decimal.Parse(Console.ReadLine());

        return new Produto(nomeProduto, categoriaSelecionada, unidadeMedida, precoAproximado, valorUnidadeMedida);
    }

    protected override bool ExisteRegistroComInformacoesExclusivas(Produto entidadeBase, int? idIgnorado = null)
    {
        Produto produto = entidadeBase;
        List<Produto> registros = repositorioProduto.SelecionarTodos();

        foreach (Produto p in registros)
        {
            if (p.Categoria.Id == produto.Categoria.Id && p.Nome == produto.Nome)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Já existe um produto com o nome \"{p.Nome}\" nessa categoria!");
                Console.WriteLine("---------------------------------");
                return true;
            }
        }
        return base.ExisteRegistroComInformacoesExclusivas(entidadeBase, idIgnorado);
    }
}
