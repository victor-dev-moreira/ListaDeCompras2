using ListaDeCompras.ConsoleApp.Compartilhado;

namespace ListaDeCompras.ConsoleApp.ModuloCategorias;

public static class GeradorIdsCategoria
{
    private static int contadorIds = 1;

    public static void AjustarContador(int ultimoId)
    {
        contadorIds = ultimoId + 1;
    }
    public static int GerarId()
    {
        return contadorIds++;
    }
}
public enum CorCategoria
{
    Branco,
    Vermelho,
    Verde,
    Azul
}
public class Categoria : EntidadeBase
{

    public Categoria()
    {
    }
    public string Nome { get; set; }
    public CorCategoria Cor { get; set; }

    public Categoria(string nome, CorCategoria cor)
    {
        Id = GeradorIdsCategoria.GerarId();
        Nome = nome;
        Cor = cor;
    }
    public override List<string> Validar()
    {
        List<string> erros = new List<string>();
        if (string.IsNullOrWhiteSpace(Nome))
            erros.Add("O campo \"Nome\" precisa ser preenchido.");

        else if (Nome.Length > 50)
            erros.Add("O campo \"Nome\" pode ter no maximo 50 caracteres.");

        if (!Enum.IsDefined(Cor))
            erros.Add("O campo \"Cor\" deve conter a selecão permitida (Branco, vermelho, verde, azul).");

        return erros;
    }
    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        Categoria categoriaAtualizada = (Categoria)entidadeAtualizada;

        Nome = categoriaAtualizada.Nome;
        Cor = categoriaAtualizada.Cor;
    }
}
