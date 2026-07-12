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
    public string Nome { get; set; }
    public Categoria Categoria { get; set; }
    public UnidadeMedidaProduto UnidadeMedida { get; set; }
    public int ValorUnidadeMedida { get; set; }
    public decimal PrecoAproximado { get; set; }

    public Produto()
    {
    }
    public Produto(string nome, Categoria categoria, UnidadeMedidaProduto unidadeMedida, decimal precoAproximado, int valorUnidadeMedida)
    {
        Id = GeradorIdsProduto.GerarId();
        Nome = nome;
        Categoria = categoria;
        UnidadeMedida = unidadeMedida;
        PrecoAproximado = precoAproximado;
        ValorUnidadeMedida = valorUnidadeMedida;
    }
    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        Produto novoProduto = (Produto)entidadeAtualizada;
        Nome = novoProduto.Nome;
        Categoria = novoProduto.Categoria;
        UnidadeMedida = novoProduto.UnidadeMedida;
        PrecoAproximado = novoProduto.PrecoAproximado;
    }

    public override List<string> Validar()
    {
        List<string> erros = new List<string>();
        if (string.IsNullOrWhiteSpace(Nome))
            erros.Add("O campo \"Nome\" deve ser preenchido!");

        else if (Nome.Length < 2 || Nome.Length > 100)
            erros.Add("O campo \"Nome\" deve ter entre 2 a 100 Caracteres!");

        if (Categoria == null)
            erros.Add("O campo \"Categoria\" deve ser preenchido!");

        if (ValorUnidadeMedida == 0)
            erros.Add("O campo \"Valor Unidade De Medida\" Não pode ter o valor 0!");

        if (Enum.IsDefined(UnidadeMedida))
            erros.Add("O campo \"Unidade De Medida\" deve conter uma selecão permitidade (Kg, Un, L, Caixa e Ml)");

        if (PrecoAproximado == 0)
            erros.Add("O campo \"Preco Aproximado\" Não pode ter o valor 0!");

        return erros;
    }
}
