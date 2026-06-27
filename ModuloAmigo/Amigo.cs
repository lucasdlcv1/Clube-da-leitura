using System;
using ClubeDaLeitura.ConsoleApp.Compartilhado;
using ClubeDaLeitura.ConsoleApp.Utilidades;

namespace ClubeDaLeitura.ConsoleApp.ModuloAmigo;

public class Amigo : EntidadeBase
{
    public string Nome { get; set; }

    public string NomeResponsavel { get; set; }

    public string Telefone { get; set; }

    public Amigo(string nome, string nomeResponsavel, string telefone)
    {
        Id = GeradorDeIDs.ObterIdAmigo();

        Nome = nome;
        NomeResponsavel = nomeResponsavel;
        Telefone = telefone;
    }
    public override void Atualizar(EntidadeBase entidadeAtualizada)
    {
        Amigo amigoAtualizado = (Amigo)entidadeAtualizada;

        this.Nome = amigoAtualizado.Nome;
        this.NomeResponsavel = amigoAtualizado.NomeResponsavel;
        this.Telefone = amigoAtualizado.Telefone;
    }
}
