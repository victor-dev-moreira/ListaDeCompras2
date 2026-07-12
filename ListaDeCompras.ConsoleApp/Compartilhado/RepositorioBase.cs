using ListaDeCompras.ConsoleApp.Compartilhado.Arquivos;
namespace ListaDeCompras.ConsoleApp.Compartilhado;

public abstract class RepositorioBase<TEntidade> where TEntidade : EntidadeBase
{
    private readonly List<TEntidade> registros;

    protected abstract List<TEntidade> ObterRegistros();

    public RepositorioBase(ContextoJson contexto)
    {
        this.contexto = contexto;
        registros = ObterRegistros();
    }
    protected readonly ContextoJson contexto;
    public void Cadastrar(TEntidade novaRegistro)
    {
        registros.Add(novaRegistro);
        contexto.Salvar();
    }
    public bool Editar(int idSelecionado, TEntidade entidadeAtualizada)
    {
        TEntidade entidadeSelecionada = SelecionarPorId(idSelecionado);

        if (entidadeSelecionada == null)
            return false;

        entidadeSelecionada.Atualizar(entidadeAtualizada);

        contexto.Salvar();

        return true;
    }

    public bool Excluir(int idSelecionado)
    {
        TEntidade registro = SelecionarPorId(idSelecionado);

        if (registro == null)
            return false;

        bool conseguiuRemover = registros.Remove(registro);

        if (!conseguiuRemover)
            return false;

        contexto.Salvar();

        return true;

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
