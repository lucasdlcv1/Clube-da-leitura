using ClubeDaLeitura.ConsoleApp.Compartilhado;
using ClubeDaLeitura.ConsoleApp.ModuloCaixa;

namespace ClubeDaLeitura.ConsoleApp.ModuloRevista;

public class TelaRevista : TelaBase, ITelaOpcoes
{
    private readonly RepositorioRevista repositorioRevista;
    private readonly RepositorioCaixa repositorioCaixa;
    public TelaRevista(String nomeRevista, RepositorioRevista repositorioRevista, RepositorioCaixa repositorioCaixa) : base("Revista", repositorioRevista)
    {
        this.repositorioRevista = repositorioRevista;
        this.repositorioCaixa = repositorioCaixa;
    }



    public void Editar()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine("Edição de Revistas");
        Console.WriteLine("------------------------------");

        // 1. Visualizar os registros existentes
        VisualizarTodos(false);

        Console.WriteLine("------------------------------");

        Console.Write("Digite o ID da revista que deseja editar: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        // 2. obter os novos dados da revista
        Revista revistaAtualizada = (Revista)ObterDadosCadastrais();

        // 3. armazenar os novos dados no repositório

        repositorioRevista.Editar(idSelecionado, revistaAtualizada);

        Console.WriteLine($"O resitro \"{revistaAtualizada.Titulo}\" foi editado com sucesso!");
        Console.WriteLine("------------------------------");
    }

    public override void VisualizarTodos(bool deveexibirCabecalho)
    {
        if (deveexibirCabecalho)
        {
            //Console.Clear();
            Console.WriteLine("------------------------------");
            Console.WriteLine("Revistas Cadastradas");
            Console.WriteLine("------------------------------");
        }

        Console.WriteLine(
            "{0, -7} | {1, -25} | {2, -6} | {3, -20} | {4, -15} | {5,-12}",
            "ID", "Título", "Edição", "Ano de Publicação", "Caixa", "Status"
        );

        object[] registros = repositorioRevista.SelecionarTodos();

        for (int i = 0; i < registros.Length; i++)
        {
            Revista revista = (Revista)registros[i];

            if (revista != null)
            {
                Console.WriteLine(
                    "{0, -7} | {1, -25} | {2, -6} | {3, -20} | {4, -15} | {5,-12}",
                    revista.Id, revista.Titulo, revista.NumeroEdicao, revista.AnoPublicacao, revista.Caixa?.Etiqueta, revista.Status.ToString()
                );
            }
        }

        if (deveexibirCabecalho)
        {
            Console.WriteLine("------------------------------");
            Console.WriteLine("Digite enter para continuar...");
            Console.ReadLine();
        }
    }


    protected override EntidadeBase ObterDadosCadastrais()
    {
        Console.Write("Digite o título da revista: ");
        string titulo = Console.ReadLine();

        Console.Write("Digite a edição da revista: ");
        int numeroEdicao = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o ano da revista: ");
        int anoPublicacao = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("-------------------------------");

        Console.WriteLine(
          "{0, -7} | {1, -20} | {2, -10} | {3, -20}",
          "ID", "Etiqueta", "Cor", "Dias de Empréstimo"
      );

        object[] registros = repositorioCaixa.SelecionarTodos();

        for (int i = 0; i < registros.Length; i++)
        {
            Caixa caixa = (Caixa)registros[i];

            if (caixa != null)
            {
                Console.WriteLine(
                    "{0, -7} | {1, -20} | {2, -10} | {3, -20}",
                    caixa.Id, caixa.Etiqueta, caixa.Cor, caixa.DiasDeEmprestimo
                );
            }
        }
        Console.WriteLine("-------------------------------");

        Console.Write("Digite o ID da caixa onde a revista está alocada: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        Caixa? caixaSelecionada = (Caixa?)repositorioCaixa.SelecionarPorId(idSelecionado);

        return new Revista(titulo, numeroEdicao, anoPublicacao, caixaSelecionada);
    }
}
