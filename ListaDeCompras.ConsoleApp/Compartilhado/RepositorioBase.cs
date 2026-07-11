namespace ListaDeCompras.ConsoleApp.Compartilhado;

public class RepositorioBase<TEntidade> where TEntidade : EntidadeBase
{
    private readonly List<TEntidade> registros = new List<TEntidade>();

    public void Cadastrar(TEntidade novaRegistro)
    {
        registros.Add(novaRegistro);
    }
    public bool Editar(int idSelecionado, TEntidade entidadeAtualizada)
    {
        TEntidade entidadeSelecionada = SelecionarPorId(idSelecionado);

        if (entidadeSelecionada == null)
            return false;

        entidadeSelecionada.Atualizar(entidadeAtualizada);

        return true;
    }

    public bool Excluir(int idSelecionado)
    {
        TEntidade registro = SelecionarPorId(idSelecionado);

        if (registro == null)
            return false;

        return registros.Remove(registro);
    }
    public List<TEntidade> SelecionarTodos()
    {
        return registros;
    }

    public TEntidade SelecionarPorId(int idSelecionado)
    {
        foreach (TEntidade o in registros)
        {
            if (o.Id == idSelecionado)
                return o;
        }
        return null;
    }
}
