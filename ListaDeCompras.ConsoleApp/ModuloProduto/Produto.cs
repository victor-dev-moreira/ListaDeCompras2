using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloCategorias;
using ListaDeCompras.ConsoleApp.Utilidades;

namespace ListaDeCompras.ConsoleApp.ModuloProduto;

public class Produto : EntidadeBase
{


    public string Nome { get; private set; }
    public Categoria Categoria { get; private set; }
    public string UnidadeMedida { get; private set; }
    public int PrecoAproximado { get; private set; }

    public Produto(string nome, Categoria categoria, string unidadeMedida, int precoAproximado)
    {
        Id = GeradorIds.ObterIdsProduto();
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
