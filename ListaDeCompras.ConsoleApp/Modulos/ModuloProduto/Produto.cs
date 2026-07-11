using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloCategorias;

namespace ListaDeCompras.ConsoleApp.ModuloProduto;

public static class GeradorIdsProduto
{
    public static int contadorIds = 1;

    public static int GerarId()
    {
        return contadorIds++;
    }
}
public enum UnidadeMedidaProduto
{
    Kg,
    Un,
    L,
    Caixa,
    Ml
}
public class Produto : EntidadeBase
{
    public string Nome { get; private set; }
    public Categoria Categoria { get; private set; }
    public UnidadeMedidaProduto UnidadeMedida { get; private set; }
    public decimal PrecoAproximado { get; private set; }

    public Produto(string nome, Categoria categoria, UnidadeMedidaProduto unidadeMedida, decimal precoAproximado)
    {
        Id = GeradorIdsProduto.GerarId();
        Nome = nome;
        Categoria = categoria;
        UnidadeMedida = unidadeMedida;
        PrecoAproximado = precoAproximado;
    }
    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        Produto novoProduto = (Produto)entidadeAtualizada;
        Nome = novoProduto.Nome;
        Categoria = novoProduto.Categoria;
        UnidadeMedida = novoProduto.UnidadeMedida;
        PrecoAproximado = novoProduto.PrecoAproximado;
    }
}
