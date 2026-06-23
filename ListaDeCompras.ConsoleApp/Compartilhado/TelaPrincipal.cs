namespace ListaDeCompras.ConsoleApp.Compartilhado;

public class TelaPrincipal()
{
    public string ObterMenuPrincipal()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Lista de Compras");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("1 - Gerenciar categorias");
        Console.WriteLine("2 - Gerenciar produtos");
        Console.WriteLine("3 - Gerenciar modulo de compras");
        Console.WriteLine("4 - Gerenciar itens da lista");
        Console.WriteLine("S - Sair");
        Console.WriteLine("---------------------------------");
        Console.Write("> ");

        string? opcaoMenuPrincipal = Console.ReadLine()?.ToUpper();
        return opcaoMenuPrincipal;
    }
}
