using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloProduto;
namespace ListaDeCompras.ConsoleApp.ModuloCategorias;

public class TelaCategoria : TelaBase<Categoria>, ITelaOpcoes, ITelaCrud
{
    public readonly RepositorioCategoria repositorioCategoria;
    public readonly RepositorioProduto repositorioProduto;
    public TelaCategoria(RepositorioCategoria repositorioCategoria, RepositorioProduto repositorioProduto) : base("Categoria", repositorioCategoria)
    {
        this.repositorioCategoria = repositorioCategoria;
        this.repositorioProduto = repositorioProduto;
    }

    public override void Visualizar(bool deveExibirCabecalho)
    {
        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Visualização de Categorias");
            Console.WriteLine("---------------------------------");
        }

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

        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Pressione enter para prosseguir...");
            Console.ReadLine();
        }
    }

    protected override Categoria ObterDadosCadastrais()
    {
        Console.Write("Digite o nome da categoria: ");
        string? nome = Console.ReadLine();

        Console.WriteLine("---------------------------------");
        Console.WriteLine("Selecione a cor da categoria");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("1- Branco (Padrão)");
        Console.WriteLine("2- Vermelho");
        Console.WriteLine("3- Verde");
        Console.WriteLine("4- Azul");
        Console.WriteLine("---------------------------------");
        Console.Write("Digite a cor da categoria: ");
        string? corSelecionada = Console.ReadLine();

        CorCategoria cor;

        switch (corSelecionada)
        {
            case "1":
                cor = CorCategoria.Branco;
                break;
            case "2":
                cor = CorCategoria.Vermelho;
                break;
            case "3":
                cor = CorCategoria.Verde;
                break;
            case "4":
                cor = CorCategoria.Azul;
                break;

            default:
                cor = CorCategoria.Branco;
                break;
        }

        return new Categoria(nome, cor);
    }

    protected override bool ExisteRegistroComInformacoesExclusivas(Categoria entidadeBase, int? idIgnorado = null)
    {
        Categoria novaCategoria = (Categoria)entidadeBase;
        List<Categoria> registros = repositorioCategoria.SelecionarTodos();

        foreach (Categoria c in registros)
        {

            if (idIgnorado != c.Id && c.Nome == novaCategoria.Nome)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Já existe um categoria como nome \"{c.Nome}\"!");
                Console.WriteLine("---------------------------------");
                return true;
            }
        }
        return base.ExisteRegistroComInformacoesExclusivas(entidadeBase, idIgnorado);
    }
    protected override bool ExistemDependenciasAtivasDoRegistro(int idRegistro)
    {
        Categoria categoria = repositorioCategoria.SelecionarPorId(idRegistro);

        List<Produto> registros = repositorioProduto.SelecionarTodos();

        foreach (Produto p in registros)
        {
            if (p.Categoria.Nome == categoria.Nome)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Não foi possivel excluir categoria pois existe um produto cadastrado na categoria!");
                Console.WriteLine("---------------------------------");
                return true;
            }
        }
        return base.ExistemDependenciasAtivasDoRegistro(idRegistro);
    }
}
