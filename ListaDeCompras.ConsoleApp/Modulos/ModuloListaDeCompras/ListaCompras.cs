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
    public string NomeDaLista { get; set; }
    public DateTime DataDeCriacao { get; set; }
    public Status StatusLista { get; set; } = Status.Aberta;
    public List<ItensDaLista> Itens { get; set; } = new List<ItensDaLista>();

    public ListaCompras()
    {
    }
    public ListaCompras(string nomeDaLista)
    {
        Id = GeradorIdsListaDeCompras.GerarId();
        NomeDaLista = nomeDaLista;
        DataDeCriacao = DateTime.Now;

    }
    public void AdicionarItem(ItensDaLista itensLista)
    {
        Itens.Add(itensLista);
        return;
    }
    public void RemoverItem(int idSelecionado)
    {
        for (int i = 0; i < Itens.Count; i++)
        {
            if (Itens[i] == null)
                continue;

            if (Itens[i].Id == idSelecionado)
            {
                Itens.RemoveAt(i);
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

    public override List<string> Validar()
    {
        List<string> erros = new List<string>();

        if (NomeDaLista.Length < 3 || NomeDaLista.Length > 100)
            erros.Add("O campo \"Nome\" deve ter entre 3 a 100 caracteres!");

        return erros;
    }
}
