using ListaDeCompras.ConsoleApp.ModuloCategorias;
namespace ListaDeCompras.ConsoleApp.Compartilhado;

public class TelaPrincipal
{
    private readonly RepositorioCategoria repositorioCategoria;

    public TelaPrincipal()
    {
        repositorioCategoria = new RepositorioCategoria();

        Categoria categoriaTeste = new Categoria("Produtos higienicos", CorCategoria.Azul);

        repositorioCategoria.Cadastrar(categoriaTeste);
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
            return new TelaCategoria(repositorioCategoria);

        if (opcaoMenuPrincipal == "2")
            return null;

        if (opcaoMenuPrincipal == "3")
            return null;

        if (opcaoMenuPrincipal == "4")
            return null;

        return null;
    }
}
