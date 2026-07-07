using System;
using ListaDeCompras.ConsoleApp.Compartilhado;
using ListaDeCompras.ConsoleApp.ModuloCategorias;

namespace ListaDeCompras.ConsoleApp.ModuloProduto;

public class TelaProduto : TelaBase
{
    public readonly RepositorioProduto repositorioProduto;
    public readonly RepositorioCategoria repositorioCategoria;
    public TelaProduto(string nomeEntidade,
    RepositorioProduto repositorioProduto,
    RepositorioCategoria repositorioCategoria) : base(nomeEntidade, repositorioProduto)
    {
        this.repositorioProduto = repositorioProduto;
        this.repositorioCategoria = repositorioCategoria;
    }

    public override void Visualizar(bool deveExibirCabecalho)
    {
        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Visualização de Produto");
            Console.WriteLine("---------------------------------");
        }

        Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -10} | {3, -15} | {4, -20}",
            "Id", "Nome", "Categoria", "Unidade Medida", "Preco Aproximado"
        );

        EntidadeBase[] registros = repositorioCategoria.SelecionarTodos();

        for (int i = 0; i < registros.Length; i++)
        {
            Produto p = (Produto)registros[i];

            if (registros[i] == null)
                continue;

            Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -10} | {3, -15} | {4, -20}",
            p.Id, p.Nome, p.Categoria.Nome, p.UnidadeMedida, p.PrecoAproximado
            );
        }

        if (deveExibirCabecalho)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Pressione enter para prosseguir...");
            Console.ReadLine();
        }
    }

    protected override EntidadeBase ObterDadosCadastrais()
    {
        Console.Write("Digite o nome do produto: ");
        string? nomeProduto = Console.ReadLine();

        Console.WriteLine(
                    "{0, -6} | {1, -20} | {2, -10}",
                    "Id", "Nome", "Cor"
                );

        EntidadeBase[] registros = repositorioCategoria.SelecionarTodos();

        for (int i = 0; i < registros.Length; i++)
        {
            Categoria c = (Categoria)registros[i];

            if (registros[i] == null)
                continue;

            Console.WriteLine(
            "{0, -6} | {1, -20} | {2, -10}",
            c.Id, c.Nome, c.Cor
            );
        }

        Console.Write("Digite o ID da categoria: ");
        int idSelecionado = int.Parse(Console.ReadLine());

        Categoria categoriaSelecionada = (Categoria)repositorioCategoria.SelecionarPorId(idSelecionado);

        Console.Write("Qual unidade de medida? (Kg, unidade, litro, caixa)");
        string unidadeMedida = Console.ReadLine();

        Console.Write("Qual preco aproximado do produto? ");
        int precoAproximado = int.Parse(Console.ReadLine());

        return new Produto(nomeProduto, categoriaSelecionada, unidadeMedida, precoAproximado);
    }
}
