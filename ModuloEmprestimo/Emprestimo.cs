using ClubeDaLeitura.ConsoleApp.Compartilhado;
using ClubeDaLeitura.ConsoleApp.ModuloAmigo;
using ClubeDaLeitura.ConsoleApp.ModuloRevista;
using ClubeDaLeitura.ConsoleApp.Utilidades;
using System;

namespace ClubeDaLeitura.ConsoleApp.ModuloEmprestimo;

public enum StatusEmprestimo
{
    Indefinido,
    Aberto,
    Concluido,
    Atrasado
}
public class Emprestimo : EntidadeBase
{
    public Revista Revista { get; private set; }
    public Amigo Amigo { get; private set; }
    public StatusEmprestimo Status { get; set; }
    public DateTime DataAbertura { get; private set; }
    public DateTime DataConclusaoPrevista
    {
        get
        {
            int diasDeEmprestimo = Revista.Caixa.DiasDeEmprestimo;

            // (data de abertura + dias da caixa)
            DateTime dataConclusaoPrevista = DataAbertura.AddDays(diasDeEmprestimo);

            return dataConclusaoPrevista;
        }
    }

    public bool EstaAberto
    {
        get
        {
            return Status == StatusEmprestimo.Aberto;
        }
    }

    public Emprestimo(Revista revista, Amigo amigo)
    {
        Id = GeradorDeIDs.ObterIdEmprestimo();
        DataAbertura = DateTime.Now;
        Status = StatusEmprestimo.Aberto;

        Revista = revista;
        Amigo = amigo;
    }

    public void Abrir()
    {
        Status = StatusEmprestimo.Aberto;
        Revista.Emprestar();
    }

    public void Concluir()
    {
        Status = StatusEmprestimo.Concluido;
        Revista.Devolver();
    }

    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        Emprestimo emprestimoAtualizado = (Emprestimo)entidadeAtualizada;

        Status = emprestimoAtualizado.Status;
    }
}
