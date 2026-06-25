namespace ClubeDaLeitura.ConsoleApp.Compartilhado;

public class TelaPrincipal
{
    public string? ObterOpcaoMenuPrincipal()
    {
        //Console.Clear();
        // Exibe o menu principal
        Console.WriteLine("------------------------------");
        Console.WriteLine("Clube da Leitura");
        Console.WriteLine("------------------------------");
        Console.WriteLine("1 - Gerenciar Caixa");
        Console.WriteLine("2 - Gerenciar Revista");
        Console.WriteLine("3 - Gerenciar amigos");
        Console.WriteLine("4 - Gerenciar empréstimos");
        Console.WriteLine("5 - Sair");
        Console.WriteLine("------------------------------");
        Console.Write("Digite a opção desejada: ");
        string? opcaoMenuPrincipal = Console.ReadLine()?.ToUpper();


        return opcaoMenuPrincipal;
    }
}
