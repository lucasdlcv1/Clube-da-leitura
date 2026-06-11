using ClubeDaLeitura.ConsoleApp.Utilidades;

namespace ClubeDaLeitura.ConsoleApp.ModuloCaixa;

public class Caixa
{
    public int Id { get; set; }
    public string Etiqueta { get; private set; }
    public string Cor { get; private set; }

    public int DiasDeEmprestimo { get; private set; }

    // Construtor de Classe
    // Toda instancia que for criada a partir dessa classe, obrigatoriamente deve passar os parametros do construtor
    public Caixa(string etiqueta, string cor, int diasDeEmprestimo)
    {
        Id = GeradorDeIDs.GerarID();

        Etiqueta = etiqueta;
        Cor = cor;
        DiasDeEmprestimo = diasDeEmprestimo;
    }

    public void Atualizar(Caixa caixaAtualizada)
    {
        Etiqueta = caixaAtualizada.Etiqueta;
        Cor = caixaAtualizada.Cor;
        DiasDeEmprestimo = caixaAtualizada.DiasDeEmprestimo;
    }
}
