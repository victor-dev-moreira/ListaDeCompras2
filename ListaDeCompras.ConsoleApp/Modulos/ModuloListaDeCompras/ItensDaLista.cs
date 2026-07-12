using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloProduto;

namespace ListaDeCompras.ConsoleApp.Modulos.ModuloListaDeCompras;

public static class GeradorIdsItens
{
    public static int contadorIds = 1;
    public static int GerarId()
    {
        return contadorIds++;
    }
}
public class ItensDaLista : EntidadeBase
{
    public int Id { get; private set; }
    public Produto Produto { get; set; }
    public int Quantidade { get; private set; }

    public decimal PrecoTotal
    {
        get
        {
            return Produto.PrecoAproximado * Quantidade;
        }
    }

    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        ItensDaLista novoItem = (ItensDaLista)entidadeAtualizada;

        Produto = novoItem.Produto;
        Quantidade = novoItem.Quantidade;
    }

    public override List<string> Validar()
    {
        throw new NotImplementedException();
    }

    public ItensDaLista(Produto produto, int quantidade)
    {
        Id = GeradorIdsItens.GerarId();
        Produto = produto;
        Quantidade = quantidade;
    }

}
