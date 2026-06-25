using ClubeDaLeitura.ConsoleApp.Compartilhado;
using ClubeDaLeitura.ConsoleApp.ModuloRevista;

namespace ClubeDaLeitura.ConsoleApp.ModuloCaixa;

public class TelaCaixa
{
    private readonly RepositorioCaixa repositorioCaixa;

    private readonly RepositorioRevista repositorioRevista;

    public TelaCaixa(RepositorioCaixa repositorioCaixa, RepositorioRevista repositorioRevista)
    {
        this.repositorioCaixa = repositorioCaixa;
        this.repositorioRevista = repositorioRevista;
    }

    public string? ObterOpcaoMenu()
    {
        //Console.Clear();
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

    public void Cadastrar()
    {
        //Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Cadastro de Caixa");
        Console.WriteLine("-------------------------------");

        Caixa novaCaixa = ObterDadosCadastrais();

        EntidadeBase[] caixas = repositorioCaixa.SelecionarTodos();

        for (int i = 0; i < caixas.Length; i++)
        {
            if (caixas[i] != null && ((Caixa)caixas[i]).Etiqueta.ToLower() == novaCaixa.Etiqueta.ToLower())
            {
                Console.WriteLine($"Já existe uma caixa cadastrada com a etiqueta \"{novaCaixa.Etiqueta}\". Por favor, escolha uma etiqueta diferente.");
                Console.WriteLine("Digite enter para continuar...");
                Console.ReadLine();
                return;
            }
        }

        repositorioCaixa.Cadastrar(novaCaixa);

        Console.WriteLine("Caixa cadastrada com sucesso!");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();
    }
    public void Editar()
    {
        //Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Edição de Caixa");
        Console.WriteLine("-------------------------------");

        VisualizarTodos(false);

        Console.Write("Digite o ID da caixa que deseja editar: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        Caixa caixaAtualizada = ObterDadosCadastrais();

        EntidadeBase[] caixas = repositorioCaixa.SelecionarTodos();

        for (int i = 0; i < caixas.Length; i++)
        {
            if (caixas[i] != null && ((Caixa)caixas[i]).Id != idSelecionado && ((Caixa)caixas[i]).Etiqueta.ToLower() == caixaAtualizada.Etiqueta.ToLower())
            {
                Console.WriteLine($"Já existe uma caixa cadastrada com a etiqueta \"{caixaAtualizada.Etiqueta}\". Por favor, escolha uma etiqueta diferente.");
                Console.WriteLine("Digite enter para continuar...");
                Console.ReadLine();
                return;
            }
        }

        repositorioCaixa.Editar(idSelecionado, caixaAtualizada);

        Console.WriteLine("-------------------------------");
        Console.WriteLine($"O registro \"{caixaAtualizada.Etiqueta}\" foi atualizado com sucesso.");
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();

    }

    internal void Excluir()
    {
        //Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Exclusão de Caixa");
        Console.WriteLine("-------------------------------");

        VisualizarTodos(false);

        Console.Write("Digite o ID da caixa que deseja excluir: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        EntidadeBase[] revistas = repositorioRevista.SelecionarTodos();

        for (int i = 0; i < revistas.Length; i++)
        {
            Revista r = (Revista)revistas[i];

            if (r == null)
                continue;

            if (r.Caixa != null && r.Caixa.Id == idSelecionado)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Não é possível excluir uma caixa com revistas vinculadas!");
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Digite ENTER para continuar");
                Console.ReadLine();

                return;
            }
        }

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
