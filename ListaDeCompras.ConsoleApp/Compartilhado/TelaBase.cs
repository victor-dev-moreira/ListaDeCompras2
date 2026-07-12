namespace ListaDeCompras.ConsoleApp.Compartilhado;

public abstract class TelaBase<TEntidade> where TEntidade : EntidadeBase
{
    private readonly string nomeEntidade = string.Empty;
    private readonly RepositorioBase<TEntidade> repositorio;

    protected TelaBase(string nomeEntidade, RepositorioBase<TEntidade> repositorio)
    {
        this.nomeEntidade = nomeEntidade;
        this.repositorio = repositorio;
    }
    public virtual string ObterMenu()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Gestão de {nomeEntidade}s");
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"1 - Cadastro de {nomeEntidade}");
        Console.WriteLine($"2 - Editar {nomeEntidade}");
        Console.WriteLine($"3 - Excluir {nomeEntidade}");
        Console.WriteLine($"4 - Visualizar {nomeEntidade}s");
        Console.WriteLine($"S - Sair");
        Console.WriteLine("---------------------------------");
        Console.Write("> ");

        string? opcaoMenu = Console.ReadLine()?.ToUpper();
        return opcaoMenu;
    }

    protected virtual bool ExisteRegistroComInformacoesExclusivas(TEntidade entidadeBase, int? idIgnorado = null)
    {
        return false;
    }

    protected virtual bool ExistemDependenciasAtivasDoRegistro(int idRegistro)
    {
        return false;
    }
    public void Cadastrar()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Gestão de {nomeEntidade}");
        Console.WriteLine("---------------------------------");

        TEntidade entidadeNova = ObterDadosCadastrais();

        if (entidadeNova == null)
            return;

        List<string> erros = entidadeNova.Validar();

        if (erros.Count > 0)
        {
            string erro = erros.First();
            Console.WriteLine("---------------------------------");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(erro);
            Console.ResetColor();
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Pressione enter para prosseguir");
            Console.ReadLine();

            Cadastrar();
            return;
        }

        if (ExisteRegistroComInformacoesExclusivas(entidadeNova))
        {
            Console.WriteLine("Pressione enter para prosseguir");
            Console.ReadLine();
            Cadastrar();

            return;
        }

        repositorio.Cadastrar(entidadeNova);

        Console.WriteLine("---------------------------------");
        Console.WriteLine($"O registro {entidadeNova.Id} foi criada com sucesso!");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Pressione enter para prosseguir");
        Console.ReadLine();
    }
    public void Editar()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Edicão de {nomeEntidade}");
        Console.WriteLine("---------------------------------");

        Visualizar(false);

        Console.WriteLine("---------------------------------");
        Console.Write("Qual Id do registro que deseja editar? ");
        int idSelecionado = int.Parse(Console.ReadLine());

        TEntidade entidadeAtualizada = ObterDadosCadastrais();

        List<string> erros = entidadeAtualizada.Validar();
        if (erros.Count > 0)
        {
            string erro = erros.First();
            Console.WriteLine("---------------------------------");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(erro);
            Console.ResetColor();
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Pressione enter para prosseguir");
            Console.ReadLine();
            Editar();

            return;
        }

        if (ExisteRegistroComInformacoesExclusivas(entidadeAtualizada, idSelecionado))
        {
            Console.WriteLine("Pressione enter para prosseguir");
            Console.ReadLine();
            Cadastrar();
            return;
        }

        repositorio.Editar(idSelecionado, entidadeAtualizada);

        Console.WriteLine("---------------------------------");
        Console.WriteLine($"O registro \"{entidadeAtualizada.Id}\" foi editado com sucesso!");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Digite ENTER para continuar");
        Console.ReadLine();
    }
    public virtual void Excluir()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Exclusão de {nomeEntidade}");
        Console.WriteLine("---------------------------------");

        Visualizar(false);

        Console.WriteLine("---------------------------------");
        Console.Write("Qual Id do registro que deseja excluir? ");
        int idSelecionado = int.Parse(Console.ReadLine());

        if (ExistemDependenciasAtivasDoRegistro(idSelecionado))
        {
            Console.WriteLine("Pressione enter para prosseguir");
            Console.ReadLine();
            return;
        }

        repositorio.Excluir(idSelecionado);
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"O registro de ID \"{idSelecionado}\" foi excluído com sucesso!");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Digite ENTER para continuar");
        Console.ReadLine();
    }

    public abstract void Visualizar(bool deveExibirCabecalho);
    protected abstract TEntidade ObterDadosCadastrais();
}
