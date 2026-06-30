using System;

namespace ClubeDaLeitura.ConsoleApp.Compartilhado;

public abstract class TelaBase
{

    private string nomeEntidade = string.Empty;

    private RepositorioBase repositorio;
    protected TelaBase(string nomeEntidade, RepositorioBase repositorio)
    {
        this.nomeEntidade = nomeEntidade;
        this.repositorio = repositorio;
    }
    public virtual string? ObterOpcaoMenu()
    {
        //Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Gestão de {nomeEntidade}");
        Console.WriteLine("------------------------------");
        Console.WriteLine($"1 - Cadastrar {nomeEntidade}");
        Console.WriteLine($"2 - Editar {nomeEntidade}");
        Console.WriteLine($"3 - Excluir {nomeEntidade}");
        Console.WriteLine($"4 - Visualizar {nomeEntidade}");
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
        Console.WriteLine($"Cadastro de {nomeEntidade}");
        Console.WriteLine("-------------------------------");

        EntidadeBase novaEntidade = ObterDadosCadastrais();

        EntidadeBase[] registros = repositorio.SelecionarTodos();

        repositorio.Cadastrar(novaEntidade);

        Console.WriteLine("Caixa cadastrada com sucesso!");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();
    }

    public void Editar()
    {
        //Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine($"Edição de {nomeEntidade}");
        Console.WriteLine("-------------------------------");

        VisualizarTodos(false);

        Console.Write("Digite o ID da caixa que deseja editar: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        EntidadeBase entidadeAtualizada = ObterDadosCadastrais();


        repositorio.Editar(idSelecionado, entidadeAtualizada);

        Console.WriteLine("-------------------------------");
        Console.WriteLine($"O registro \"{entidadeAtualizada.Id}\" foi atualizado com sucesso.");
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();

    }

    internal void Excluir()
    {
        //Console.Clear();
        Console.WriteLine("-------------------------------");
        Console.WriteLine($"Exclusão de {nomeEntidade}");
        Console.WriteLine("-------------------------------");

        VisualizarTodos(false);

        Console.Write("Digite o ID da caixa que deseja excluir: ");
        int idSelecionado = Convert.ToInt32(Console.ReadLine());

        repositorio.Excluir(idSelecionado);

        Console.WriteLine("-------------------------------");
        Console.WriteLine($"O registro de ID \"{idSelecionado}\" foi excluído com sucesso.");
        Console.WriteLine("-------------------------------");
        Console.WriteLine("Digite enter para continuar...");
        Console.ReadLine();
    }
    public abstract void VisualizarTodos(bool deveExibirCabecalho);
    protected abstract EntidadeBase ObterDadosCadastrais();
}
