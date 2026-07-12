using System.Text.Json;
using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.Compartilhado.Arquivos;
using ListaDeCompras.ConsoleApp.ModuloCategorias;
using ListaDeCompras.ConsoleApp.Modulos.ModuloListaDeCompras;

ContextoJson contexto = new ContextoJson();

try
{
    contexto.Carregar();
}
catch (JsonException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(ex.Message);
    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Formato do arquivo de armazenamento está corrompido.");
    Console.WriteLine("Prosseguir com alteracões pode causar a sobrescrita dos dados.");
    Console.ResetColor();
    Console.ReadLine();
}
catch
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Ocorreu um erro inesperado. O programa irá encerrar em 3 segundos...");
    Console.ResetColor();
    Thread.Sleep(TimeSpan.FromSeconds(3));

    return;
}

TelaPrincipal telaPrincipal = new TelaPrincipal(contexto);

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
