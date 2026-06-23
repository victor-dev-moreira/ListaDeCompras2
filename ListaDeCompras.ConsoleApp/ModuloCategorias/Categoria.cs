using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.Utilidades;

namespace ListaDeCompras.ConsoleApp.ModuloCategorias;

public class Categoria : EntidadeBase
{
    public string Nome { get; private set; }
    public string Cor { get; private set; }

    public Categoria(string nome, string cor)
    {
        Id = GeradorIds.ObterIdsCategoria();
        Nome = nome;
        Cor = cor;
    }
    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        Categoria categoriaAtualizada = (Categoria)entidadeAtualizada;

        Nome = categoriaAtualizada.Nome;
        Cor = categoriaAtualizada.Cor;
    }
}
