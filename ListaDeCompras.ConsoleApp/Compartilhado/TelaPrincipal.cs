using ListaDeCompras.ConsoleApp.ModuloCategorias;
using ListaDeCompras.ConsoleApp.ModuloProduto;
using ListaDeCompras.ConsoleApp.Modulos.ModuloListaDeCompras;
namespace ListaDeCompras.ConsoleApp.Compartilhado;

public class TelaPrincipal
{
    private readonly RepositorioCategoria repositorioCategoria;
    private readonly RepositorioProduto repositorioProduto;
    private readonly RepositorioListaCompras repositorioListaCompras;

    public TelaPrincipal()
    {
        repositorioCategoria = new RepositorioCategoria();
        repositorioProduto = new RepositorioProduto();
        repositorioListaCompras = new RepositorioListaCompras();

        ListaCompras listaComprasTeste = new ListaCompras("Compras Do Mês");
        Categoria categoriaTeste = new Categoria("Produtos higienicos", CorCategoria.Azul);

        repositorioCategoria.Cadastrar(categoriaTeste);

        Produto produtoTeste = new Produto("Detergente",
        categoriaTeste,
        UnidadeMedidaProduto.Un,
        3.45m);

        repositorioProduto.Cadastrar(produtoTeste);
        listaComprasTeste.AdicionarItem(new ItensDaLista(produtoTeste, 3));
        repositorioListaCompras.Cadastrar(listaComprasTeste);
    }
    public ITelaOpcoes ObterMenuPrincipal()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Lista De Compras");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("1 - Gerenciar categorias");
        Console.WriteLine("2 - Gerenciar produtos");
        Console.WriteLine("3 - Gerenciar lista de compras");
        Console.WriteLine("S - Sair");
        Console.WriteLine("---------------------------------");
        Console.Write("> ");

        string? opcaoMenuPrincipal = Console.ReadLine()?.ToUpper();

        if (opcaoMenuPrincipal == "1")
            return new TelaCategoria(repositorioCategoria, repositorioProduto);

        if (opcaoMenuPrincipal == "2")
            return new TelaProduto(repositorioProduto, repositorioCategoria);

        if (opcaoMenuPrincipal == "3")
            return new TelaListaCompras(repositorioListaCompras, repositorioProduto);

        return null;
    }
}
