using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.Compartilhado.Arquivos;
using ListaDeCompras.ConsoleApp.ModuloCategorias;
using ListaDeCompras.ConsoleApp.Modulos.ModuloListaDeCompras;

TelaPrincipal telaPrincipal = new TelaPrincipal();

while (true)
{
    ITelaOpcoes telaSelecionada = telaPrincipal.ObterMenuPrincipal();

    if (telaSelecionada == null)
        break;

    while (true)
    {
        if (telaSelecionada is ITelaCrud telaBase)
        {
            string opcaoMenuInterno = telaSelecionada.ObterMenu();
            if (opcaoMenuInterno == "S")
                break;

            else if (opcaoMenuInterno == "1")
                telaBase.Cadastrar();

            else if (opcaoMenuInterno == "2")
                telaBase.Editar();

            else if (opcaoMenuInterno == "3")
                telaBase.Excluir();

            else if (opcaoMenuInterno == "4")
                telaBase.Visualizar(true);

            if (telaBase is TelaListaCompras telaListaCompras)
            {
                if (opcaoMenuInterno == "5")
                    telaListaCompras.AdicionarItem();

                else if (opcaoMenuInterno == "6")
                    telaListaCompras.RemoverItem();

                else if (opcaoMenuInterno == "7")
                    telaListaCompras.VisualizarItens(true);
            }
        }
    }
}
