using ClubeDaLeitura.ConsoleApp.Compartilhado;
using ClubeDaLeitura.ConsoleApp.ModuloRevista;

namespace ClubeDaLeitura.ConsoleApp.ModuloCaixa;

public class TelaCaixa : TelaBase, ITelaOpcoes
{
    private readonly RepositorioCaixa repositorioCaixa;
    private readonly RepositorioRevista repositorioRevista;

    public TelaCaixa(string nomeEntidade, RepositorioCaixa repositorioCaixa, RepositorioRevista repositorioRevista) : base("Caixa", repositorioCaixa)
    {
        this.repositorioCaixa = repositorioCaixa;
        this.repositorioRevista = repositorioRevista;
    }

    public override void VisualizarTodos(bool deveExibirCabecalho)
    {
        if (deveExibirCabecalho)
        {
            //Console.Clear();
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Visualização de Caixas");
            Console.WriteLine("-------------------------------");

        }

        Console.WriteLine(
            "{0, -7} | {1, -20} | {2, -10} | {3, -20}",
            "ID", "Etiqueta", "Cor", "Dias de Empréstimo"
        );

        EntidadeBase[] registros = repositorioCaixa.SelecionarTodos();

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

        if (deveExibirCabecalho)
        {
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Digite enter para continuar...");
            Console.ReadLine();
        }

    }

    protected override EntidadeBase ObterDadosCadastrais()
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
