using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloCategorias;
using ListaDeCompras.ConsoleApp.Utilidades;


RepositorioCategoria repositorioCategoria = new RepositorioCategoria();
TelaPrincipal telaPrincipal = new TelaPrincipal();
TelaCategoria telaCategoria = new TelaCategoria("Categoria", repositorioCategoria);

while (true)
{
    string opcaoMenuPrincipal = telaPrincipal.ObterMenuPrincipal();

    if (opcaoMenuPrincipal == "S")
        break;

    if (opcaoMenuPrincipal == "1") // Categoria
    {
        while (true)
        {
            string opcaoMenuInterno = telaCategoria.ObterMenu();

            if (opcaoMenuInterno == "S")
                break;

            else if (opcaoMenuInterno == "1")
            {
                telaCategoria.Cadastrar();
            }
            else if (opcaoMenuInterno == "2")
            {
                telaCategoria.Editar();
            }
            else if (opcaoMenuInterno == "3")
            {
                telaCategoria.Excluir();
            }
            else if (opcaoMenuInterno == "4")
            {
                telaCategoria.Visualizar(true);
            }
        }
    }
    else if (opcaoMenuPrincipal == "2") // Revistas
    {
        string opcaoMenuInterno = null;
        if (opcaoMenuInterno == "S")
            break;

        else if (opcaoMenuInterno == "1")
        {

        }
        else if (opcaoMenuInterno == "2")
        {

        }
        else if (opcaoMenuInterno == "3")
        {

        }
        else if (opcaoMenuInterno == "4")
        {

        }
    }
    else if (opcaoMenuPrincipal == "3") // Amigos
    {
        string opcaoMenuInterno = null;
        if (opcaoMenuInterno == "S")
            break;

        else if (opcaoMenuInterno == "1")
        {

        }
        else if (opcaoMenuInterno == "2")
        {

        }
        else if (opcaoMenuInterno == "3")
        {

        }
        else if (opcaoMenuInterno == "4")
        {

        }
    }
    else if (opcaoMenuPrincipal == "4") // Emprestimos
    {
        string opcaoMenuInterno = null;
        if (opcaoMenuInterno == "S")
            break;

        else if (opcaoMenuInterno == "1")
        {

        }
        else if (opcaoMenuInterno == "2")
        {

        }
        else if (opcaoMenuInterno == "3")
        {

        }
        else if (opcaoMenuInterno == "4")
        {

        }
    }
}
