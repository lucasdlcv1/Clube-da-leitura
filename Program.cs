using ClubeDaLeitura.ConsoleApp.Compartilhado;
using ClubeDaLeitura.ConsoleApp.ModuloCaixa;

RepositorioCaixa repositorioCaixa = new RepositorioCaixa();

TelaCaixa telaCaixa = new TelaCaixa(repositorioCaixa);

TelaPrincipal telaPrincipal = new TelaPrincipal();

while (true)
{

    string? opcaoMenuPrincipal = telaPrincipal.ObterOpcaoMenuPrincipal();

    if (opcaoMenuPrincipal == "s")
        break;


    while (true)
    {
        if (opcaoMenuPrincipal == "1")
        {
            string? opcaoMenuInterno = telaCaixa.ObterOpcaoMenu();

            if (opcaoMenuInterno == "s")
                break;

            if (opcaoMenuInterno == "1")
                telaCaixa.CadastrarCaixa();

            else if (opcaoMenuInterno == "2")
                telaCaixa.Editar();

            else if (opcaoMenuInterno == "3")
                telaCaixa.Excluir();

            else if (opcaoMenuInterno == "4")
                telaCaixa.VisualizarTodos(true);

            else
                Console.WriteLine("Opção inválida. Por favor, tente novamente.");

        }
        else if (opcaoMenuPrincipal == "2")
            Console.WriteLine("Opção 2 selecionada: Cadastrar Revista");
        // Lógica para cadastrar revista
        else if (opcaoMenuPrincipal == "3")
            Console.WriteLine("Opção 3 selecionada: Gerenciar amigos");
        // Lógica para gerenciar amigos
        else if (opcaoMenuPrincipal == "4")
            Console.WriteLine("Opção 4 selecionada: Gerenciar empréstimos");
        // Lógica para gerenciar empréstimos
        else
            Console.WriteLine("Opção inválida. Por favor, tente novamente.");
    }

}
