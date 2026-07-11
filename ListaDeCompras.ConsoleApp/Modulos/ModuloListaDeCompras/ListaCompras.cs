using ListaDeCompras.ConsoleApp.Compartilhado;

namespace ListaDeCompras.ConsoleApp.Modulos.ModuloListaDeCompras;

public static class GeradorIdsListaDeCompras
{
    private static int contadorIds = 1;

    public static int GerarId()
    {
        return contadorIds++;
    }
}
public enum Status
{
    Aberta,
    Concluida
}
public class ListaCompras : EntidadeBase
{
    public string NomeDaLista { get; private set; }
    public DateTime DataDeCriacao { get; private set; }
    public Status StatusLista { get; private set; } = Status.Aberta;
    public ItensDaLista[] Itens { get; set; } = new ItensDaLista[100];

    public ListaCompras(string nomeDaLista)
    {
        Id = GeradorIdsListaDeCompras.GerarId();
        NomeDaLista = nomeDaLista;
        DataDeCriacao = DateTime.Now;

    }
    public void AdicionarItem(ItensDaLista itensLista)
    {
        for (int i = 0; i < Itens.Length; i++)
        {
            if (Itens[i] == null)
            {
                Itens[i] = itensLista;
                return;
            }
        }
    }
    public void RemoverItem(int idSelecionado)
    {
        for (int i = 0; i < Itens.Length; i++)
        {
            if (Itens[i] == null)
                continue;

            if (Itens[i].Id == idSelecionado)
            {
                Itens[i] = null;
                return;
            }
        }
    }
    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        ListaCompras novaLista = (ListaCompras)entidadeAtualizada;

        NomeDaLista = novaLista.NomeDaLista;
        DataDeCriacao = novaLista.DataDeCriacao;
        StatusLista = novaLista.StatusLista;
    }
}
