using System;
using PousadaRecanto.Dominio;
using System.Collections.Generic;

namespace PousadaRecanto.Aplicacao {
    internal class GerenciadorPousada {
        private readonly List<Quarto> _quartos = new List<Quarto>();
        private readonly List<Hospedagem> _hospedagens = new List<Hospedagem>();

        public void CadastrarQuarto(Quarto QuartoAtual) {
            if (QuartoAtual == null)
                throw new ArgumentException("Informe o quarto. ");

            foreach (Quarto existente in _quartos) {
                if (existente.Numero == QuartoAtual.Numero)
                    throw new InvalidOperationException($"Já existe um quarto com número {QuartoAtual.Numero}");
            }
            _quartos.Add(QuartoAtual);
        }
        private Quarto BuscarQuarto(int _numero) {
            foreach (Quarto quarto in _quartos) {
                if (quarto.Numero == _numero) {
                    return quarto;
                }
            }
            throw new InvalidOperationException($"Quarto {_numero} não encontrado");
        }
        private bool cpfpossuiHospedagemAtiva(string CPFbuscado) {
            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa && HospedagemNaLista.Hospede.Cpf == CPFbuscado)
                    return true;

            return false;
        }
        private Hospedagem BuscarHospededagemAtiva(int NumeroQuarto) {
            BuscarQuarto(NumeroQuarto);
            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Quarto.Numero == NumeroQuarto)
                    return HospedagemNaLista;

            throw new InvalidOperationException($"O quarto {NumeroQuarto} não possuim hospedagem ativa.");
        }
        public List<Quarto> ListarQuarto() {
            return new List<Quarto>(_quartos);
        }
        public List<Hospedagem> ListarHospedagensAtivas() {
            List<Hospedagem> SomenteAtivas = new List<Hospedagem>();
            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa)
                    SomenteAtivas.Add(HospedagemNaLista);
            return SomenteAtivas;
        }
        public List<Quarto> ListarQuartoDisponiveis(int quantidadeHospedes) {
            List<Quarto> _disponiveis = new List<Quarto>();

            foreach (Quarto quartoDaLista in _quartos) {
                bool quartoVago = quartoDaLista.status == StatusQuarto.Disponivel;

                if (quartoVago && quartoDaLista.ComportaHospedes(quantidadeHospedes))
                    _disponiveis.Add(quartoDaLista);
            }
            return _disponiveis;
        }
        public decimal SimularValor(int NumeroQuarto, int QuantidadeHospedes, int Noites) {
            Quarto quarto = BuscarQuarto(NumeroQuarto);
            return quarto.CalcularValorHospedagem(Noites, QuantidadeHospedes);

        }
        public Hospedagem RealizarCheckin(int NumeroQuarto, Hospede hospede, int QuantidadeHospedes, int Noites) {
            Quarto quarto = BuscarQuarto(NumeroQuarto);

            Hospedagem hospedagem = new Hospedagem(hospede, quarto, QuantidadeHospedes, Noites);

            if (cpfpossuiHospedagemAtiva(hospede.Cpf))
                throw new InvalidOperationException($"O CPF {hospede.Cpf} já possui uma hospedagem ativa. ");

            quarto.Ocupar();
            _hospedagens.Add(hospedagem);
            return hospedagem;
        }
        public void RegistrarConsumo(int NumeroQuarto, string Descricao, decimal ValorUnitario, int Quantidade) {
            Hospedagem hospedagem = BuscarHospededagemAtiva(NumeroQuarto);
            Consumo consumoDaVez = new Consumo(Descricao, ValorUnitario, Quantidade);
            hospedagem.AdicionarConsumo(consumoDaVez);
        }
        public Hospedagem RealizarCheckOut(int NumeroQuarto) {
            Hospedagem hospedagem = BuscarHospededagemAtiva(NumeroQuarto);
            hospedagem.Encerrar();
            hospedagem.Quarto.Liberar();

            return hospedagem;
        }
        public void ConcluirLimpeza(int NumeroQuarto) {
            Quarto quarto = BuscarQuarto(NumeroQuarto);
            quarto.ConcluirLimpez();
        }

        public decimal CalcularFaturamento() {
            decimal total = 0;

            foreach (Hospedagem hospedagem in _hospedagens)
                if (!hospedagem.Ativa)
                    total = total + hospedagem.calcularValorTotal();

            return total;
        }
    }
}
