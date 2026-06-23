using ListaDeCompras.ConsoleApp.Compartilhado;
namespace ListaDeCompras.ConsoleApp.ModuloCategorias;

public class TelaCategoria : TelaBase
{
    public readonly RepositorioCategoria repositorioCategoria;
    public TelaCategoria(string nomeEntidade,
    RepositorioCategoria repositorioCategoria) : base(nomeEntidade, repositorioCategoria)
    {
        this.repositorioCategoria = repositorioCategoria;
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

        EntidadeBase[] registros = repositorioCategoria.SelecionarTodos();

        for (int i = 0; i < registros.Length; i++)
        {
            Categoria c = (Categoria)registros[i];

            if (registros[i] == null)
                continue;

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

    protected override EntidadeBase ObterDadosCadastrais()
    {
        Console.Write("Digite o nome da categoria: ");
        string? nomeCategoria = Console.ReadLine();

        Console.Write("Digite a cor da categoria: ");
        string? corCategoria = Console.ReadLine();

        Categoria categoriaNova = new Categoria(nomeCategoria, corCategoria);

        return categoriaNova;
    }
}
