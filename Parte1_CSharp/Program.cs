using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Solicitacao
{
    public string NomeSolicitante { get; set; }
    public string TipoServico { get; set; }
    public string Descricao { get; set; }
    public string Protocolo { get; set; }

    public Solicitacao(string nome, string tipo, string desc, string protocolo)
    {
        NomeSolicitante = nome;
        TipoServico = tipo;
        Descricao = desc;
        Protocolo = protocolo;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Sistema de Solicitação de Serviços Internos ---");

        var listaDeSolicitacoes = new List<Solicitacao>();
        string caminhoArquivo = "solicitacoes.txt";
        int numeroProtocolo = 1;
        int anoAtual = DateTime.Now.Year;

        try
        {

            string[] linhas = File.ReadAllLines(caminhoArquivo);

            foreach (var linha in linhas)
            {
                string[] dados = linha.Split(';');

                if (dados.Length == 3)
                {
  
                    string nome = dados[0].Trim();
                    string tipo = dados[1].Trim();
                    string descricao = dados[2].Trim();
                    string protocoloGerado = $"SC-{numeroProtocolo:D4}/{anoAtual}";

                    var novaSolicitacao = new Solicitacao(nome, tipo, descricao, protocoloGerado);
                    listaDeSolicitacoes.Add(novaSolicitacao);

                    numeroProtocolo++;
                }
            }

            Console.WriteLine($"\n{listaDeSolicitacoes.Count} solicitações foram processadas com sucesso.\n");
            Console.WriteLine("--- Protocolos Gerados (Ordenados por Tipo de Serviço) ---");

            var solicitacoesOrdenadas = listaDeSolicitacoes.OrderBy(s => s.TipoServico);

            foreach (var solicitacao in solicitacoesOrdenadas)
            {
                Console.WriteLine($"  Protocolo: {solicitacao.Protocolo}");
                Console.WriteLine($"  Tipo de Serviço: {solicitacao.TipoServico}");
                Console.WriteLine($"  Solicitante: {solicitacao.NomeSolicitante}");
                Console.WriteLine($"  Descrição: {solicitacao.Descricao}");
                Console.WriteLine("-----------------------------------------------------");
            }
        }
        catch (FileNotFoundException)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Erro: O arquivo '{caminhoArquivo}' não foi encontrado.");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ocorreu um erro inesperado: {ex.Message}");
            Console.ResetColor();
        }
    }
}