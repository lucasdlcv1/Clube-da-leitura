namespace ClubeDaLeitura.ConsoleApp.ModuloCaixa;

public class TelaCaixa
{
    private RepositorioCaixa repositorioCaixa;

    public TelaCaixa(RepositorioCaixa repositorioCaixa)
    {
        this.repositorioCaixa = repositorioCaixa;
    }

    public string? ObterOpcaoMenu()
    {
        Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine("Gestão de Caixas");
        Console.WriteLine("------------------------------");
        Console.WriteLine("1 - Cadastrar caixa");
        Console.WriteLine("2 - Editar caixa");
        Console.WriteLine("3 - Excluir caixa");
        Console.WriteLine("4 - Visualizar caixas");
        Console.WriteLine("5 - Sair");
        Console.WriteLine("------------------------------");
        Console.Write("Digite a opção desejada: ");

        string? opcaoMenuInterno = Console.ReadLine()?.ToUpper();

        return opcaoMenuInterno;
    }

    public void CadastrarCaixa()
    {
        Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Cadastro de Caixa");
        Console.WriteLine("-------------------------------");

        Caixa novaCaixa = ObterDadosCadastrais();

        repositorioCaixa.Cadastrar(novaCaixa);

        Console.WriteLine("Caixa cadastrada com sucesso!");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();
    }

    public void Editar()
    {
        Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Edição de Caixa");
        Console.WriteLine("-------------------------------");

        VisualizarTodos(false);

        Console.Write("Digite o ID da caixa que deseja editar: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        Caixa caixaAtualizada = ObterDadosCadastrais();

        repositorioCaixa.Editar(idSelecionado, caixaAtualizada);

        Console.WriteLine("-------------------------------");
        Console.WriteLine($"O registro \"{caixaAtualizada.Etiqueta}\" foi atualizado com sucesso.");
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();

    }

    internal void Excluir()
    {
        Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Exclusão de Caixa");
        Console.WriteLine("-------------------------------");

        VisualizarTodos(false);

        Console.Write("Digite o ID da caixa que deseja excluir: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        repositorioCaixa.Excluir(idSelecionado);

        Console.WriteLine("-------------------------------");
        Console.WriteLine($"O registro de ID \"{idSelecionado}\" foi excluído com sucesso.");
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();
    }
    public void VisualizarTodos(bool deveExibirCabecalho)
    {
        if (deveExibirCabecalho)
        {
            Console.Clear();
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Visualização de Caixas");
            Console.WriteLine("-------------------------------");

        }

        Console.WriteLine(
            "{0, -7} | {1, -20} | {2, -10} | {3, -20}",
            "ID", "Etiqueta", "Cor", "Dias de Empréstimo"
        );

        Caixa[] registros = repositorioCaixa.SelecionarTodos();

        for (int i = 0; i < registros.Length; i++)
        {
            Caixa caixa = registros[i];

            if (caixa != null)
            {
                Console.WriteLine(
                    "{0, -7} | {1, -20} | {2, -10} | {3, -20}",
                    caixa.Id, caixa.Etiqueta, caixa.Cor, caixa.DiasDeEmprestimo
                );
            }
        }

        if (deveExibirCabecalho)
        {
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Digite enter para continuar...");
            Console.ReadLine();
        }

    }
    private Caixa ObterDadosCadastrais()
    {
        Console.Write("Digite a etiqueta da caixa: ");
        string etiqueta = Console.ReadLine();

        Console.Write("Digite a cor da caixa: ");
        string cor = Console.ReadLine();

        Console.Write("Digite os dias de empréstimo: ");
        int diasDeEmprestimo = int.Parse(Console.ReadLine());

        Caixa novaCaixa = new Caixa(etiqueta, cor, diasDeEmprestimo);

        return novaCaixa;
    }


}
