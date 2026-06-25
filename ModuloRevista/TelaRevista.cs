using ClubeDaLeitura.ConsoleApp.ModuloCaixa;

namespace ClubeDaLeitura.ConsoleApp.ModuloRevista;

public class TelaRevista
{
    private readonly RepositorioRevista repositorioRevista;
    private readonly RepositorioCaixa repositorioCaixa;
    public TelaRevista(RepositorioRevista repositorioRevista, RepositorioCaixa repositorioCaixa)
    {
        this.repositorioRevista = repositorioRevista;
        this.repositorioCaixa = repositorioCaixa;
    }

    public string? ObterOpcaoMenu()
    {
        //Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine("Gestão de Revistas");
        Console.WriteLine("------------------------------");
        Console.WriteLine("1 - Cadastrar revista");
        Console.WriteLine("2 - Editar revista");
        Console.WriteLine("3 - Excluir revista");
        Console.WriteLine("4 - Visualizar revistas");
        Console.WriteLine("5 - Sair");
        Console.WriteLine("------------------------------");
        Console.Write("Digite a opção desejada: ");

        string? opcaoMenuInterno = Console.ReadLine()?.ToUpper();

        return opcaoMenuInterno;
    }

    public void Cadastrar()
    {
        //Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine("Cadastro de Revistas");
        Console.WriteLine("------------------------------");

        Revista novaRevista = ObterDadosCadastrais();
        repositorioRevista.Cadastrar(novaRevista);

        Console.WriteLine("------------------------------");
        Console.WriteLine($"O registro \"{novaRevista.Titulo}\" foi cadastrado com sucesso!");
        Console.WriteLine("------------------------------");

        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();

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
        Revista revistaAtualizada = ObterDadosCadastrais();

        // 3. armazenar os novos dados no repositório

        repositorioRevista.Editar(idSelecionado, revistaAtualizada);

        Console.WriteLine($"O resitro \"{revistaAtualizada.Titulo}\" foi editado com sucesso!");
        Console.WriteLine("------------------------------");
    }

    public void Excluir()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine("Exclusão de Revistas");
        Console.WriteLine("------------------------------");

        VisualizarTodos(false);

        Console.WriteLine("------------------------------");
        Console.Write("Digite o ID da revista que deseja excluir: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        repositorioRevista.Excluir(idSelecionado);

        Console.WriteLine($"O resitro \"{idSelecionado}\" foi excluído com sucesso!");
        Console.WriteLine("------------------------------");
    }

    public void VisualizarTodos(bool deveexibirCabecalho)
    {
        if (deveexibirCabecalho)
        {
            //Console.Clear();
            Console.WriteLine("------------------------------");
            Console.WriteLine("Revistas Cadastradas");
            Console.WriteLine("------------------------------");
        }

        Console.WriteLine(
            "{0, -7} | {1, -25} | {2, -6} | {3, -20} | {4, -15}",
            "ID", "Título", "Edição", "Ano de Publicação", "Caixa"
        );

        object[] registros = repositorioRevista.SelecionarTodos();

        for (int i = 0; i < registros.Length; i++)
        {
            Revista revista = (Revista)registros[i];

            if (revista != null)
            {
                Console.WriteLine(
                    "{0, -7} | {1, -25} | {2, -6} | {3, -20} | {4, -15}",
                    revista.Id, revista.Titulo, revista.NumeroEdicao, revista.AnoPublicacao, revista.Caixa?.Etiqueta ?? "Não alocada"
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


    private Revista ObterDadosCadastrais()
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
