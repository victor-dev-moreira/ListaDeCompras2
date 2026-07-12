using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloProduto;

namespace ListaDeCompras.ConsoleApp.Modulos.ModuloListaDeCompras;

public class TelaListaCompras : TelaBase<ListaCompras>, ITelaOpcoes, ITelaCrud
{
    public readonly RepositorioListaCompras repositorioListaCompras;
    private readonly RepositorioProduto repositorioProduto;

    public TelaListaCompras(
    RepositorioListaCompras repositorioListaCompras, RepositorioProduto repositorioProduto) : base("Lista De Compras", repositorioListaCompras)
    {
        this.repositorioListaCompras = repositorioListaCompras;
        this.repositorioProduto = repositorioProduto;
    }


    public override string ObterMenu()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Gestão de Lista De Compras");
        Console.WriteLine("---------------------------------");
        Console.WriteLine($"1 - Cadastrar Lista De Compras");
        Console.WriteLine($"2 - Editar Lista De Compras");
        Console.WriteLine($"3 - Excluir Lista De Compras");
        Console.WriteLine($"4 - Visualizar Lista De Compras");
        Console.WriteLine($"5 - Adicionar Item na Lista De Compras");
        Console.WriteLine($"6 - Remover item da lista de compras");
        Console.WriteLine($"7 - Visualizar itens da Lista De Compras");
        Console.WriteLine($"S - Sair");
        Console.WriteLine("---------------------------------");
        Console.Write("> ");

        string? opcaoMenu = Console.ReadLine()?.ToUpper();
        return opcaoMenu;
    }

    public void AdicionarItem()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Adicionar item na lista de compras");
        Console.WriteLine("---------------------------------");

        Visualizar(false);

        Console.WriteLine("---------------------------------");
        Console.Write("Qual ID da lista que deseja adicionar o item? ");
        int idSelecionadoLista = int.Parse(Console.ReadLine());

        ListaCompras listaSelecionada = repositorioListaCompras.SelecionarPorId(idSelecionadoLista);

        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Gestão da lista \"{listaSelecionada.NomeDaLista}\"");
        Console.WriteLine("---------------------------------");

        VisualizarProdutos();

        Console.Write("Qual ID do produto que deseja adicionar na lista? ");
        int idSelcionadoProduto = int.Parse(Console.ReadLine());

        Console.WriteLine("---------------------------------");

        Console.Write("Qual quantidade deseja adicionar? ");
        int quantidade = int.Parse(Console.ReadLine());

        Produto produtoSelecionado = repositorioProduto.SelecionarPorId(idSelcionadoProduto);

        ItensDaLista novoItem = new ItensDaLista(produtoSelecionado, quantidade);

        Console.Write($"Deseja realmente adicionar o produto {produtoSelecionado.Nome} {quantidade}x na lista? (S/N)");
        string decisao = Console.ReadLine();

        if (decisao.ToUpper() != "S")
            return;

        listaSelecionada.AdicionarItem(novoItem);

        repositorioListaCompras.Editar(idSelecionadoLista, listaSelecionada);

        Console.WriteLine("---------------------------------");
        Console.WriteLine($"O item {produtoSelecionado.Nome} {quantidade}x foi adicionado com sucesso!");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Pressione enter para prosseguir");
        Console.ReadLine();
    }

    public void RemoverItem()
    {
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Remocão de Lista De Compras");
        Console.WriteLine("---------------------------------");

        ListaCompras listaSelecionada = VisualizarItens(false);

        Console.WriteLine("---------------------------------");
        Console.Write("Qual ID Do item que deseja remover? ");
        int idItemSelecionado = int.Parse(Console.ReadLine());

        listaSelecionada.RemoverItem(idItemSelecionado);

        repositorioListaCompras.Editar(listaSelecionada.Id, listaSelecionada);

        Console.WriteLine("---------------------------------");
        Console.WriteLine($"O item foi removido com sucesso!");
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Pressione enter para prosseguir");
        Console.ReadLine();
    }

    public ListaCompras VisualizarItens(bool deveExibirCabecalho)
    {
        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Visualização de Listas De Compras");
            Console.WriteLine("---------------------------------");
        }

        Visualizar(false);

        Console.WriteLine("---------------------------------");
        Console.Write("Qual ID da lista que deseja adicionar o item? ");
        int idSelecionadoLista = int.Parse(Console.ReadLine());

        ListaCompras listaSelecionada = repositorioListaCompras.SelecionarPorId(idSelecionadoLista);

        Console.WriteLine("---------------------------------");
        Console.WriteLine($"Gestão da lista \"{listaSelecionada.NomeDaLista}\"");
        Console.WriteLine("---------------------------------");

        Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -20}",
            "Id", "Nome", "Quantidade", "Preco Total"
        );

        List<ItensDaLista> itensLista = listaSelecionada.Itens;

        foreach (ItensDaLista itens in itensLista)
        {

            Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -20}",
            itens.Id, itens.Produto.Nome, itens.Quantidade, itens.PrecoTotal.ToString("C2")
            );
        }

        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Pressione enter para prosseguir...");
            Console.ReadLine();
        }

        return listaSelecionada;
    }

    private void VisualizarProdutos()
    {

        Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -20} | {4, -20}",
            "Id", "Nome", "Categoria", "Unidade Medida", "Preco Aproximado"
        );

        List<Produto> registros = repositorioProduto.SelecionarTodos();

        foreach (Produto p in registros)
        {
            Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -20} | {4, -20}",
            p.Id,
            p.Nome,
            p.Categoria.Nome,
            string.Join(" ", p.ValorUnidadeMedida, p.UnidadeMedida),
            p.PrecoAproximado
            );
        }
    }
    public override void Visualizar(bool deveExibirCabecalho)
    {
        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Visualização de Lista De Compras");
            Console.WriteLine("---------------------------------");
        }

        Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -10}",
            "Id", "Nome", "Data de Criacao", "Status"
        );

        List<ListaCompras> registros = repositorioListaCompras.SelecionarTodos();

        foreach (ListaCompras l in registros)
        {
            Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -20} | {3, -10}",
            l.Id, l.NomeDaLista, l.DataDeCriacao.ToShortDateString(), l.StatusLista
            );
        }

        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Pressione enter para prosseguir...");
            Console.ReadLine();
        }
    }
    protected override ListaCompras ObterDadosCadastrais()
    {
        Console.Write("Qual nome da lista? ");
        string? nome = Console.ReadLine();
        return new ListaCompras(nome);
    }
}
