using System;
using System.Collections.Generic;

namespace PousadaRecanto.Dominio
{
    internal class Hospedagem{
        private readonly List<Consumo> _consumos = new List<Consumo>();
        public IReadOnlyList<Consumo> Consumos => new List<Consumo>();

        public Hospede Hospede { get; private set; }
        public Quarto Quarto { get; private set; }
        public int QuantidadeHospedes { get; private set; }
        public int Noites { get; private set; }
        public bool Ativa { get; private set; }

        

        public Hospedagem(Hospede _hospede, Quarto _quarto, int _quantidadehospede, int _noite){
            if (_hospede == null)
                throw new ArgumentException("Informe o Hóspede responsável. ");
            if (_quarto == null)
                throw new ArgumentException("Informe o quarto. ");

            _quarto.ValidarHospedagem(_noite, _quantidadehospede);

            Ativa = true;
            Hospede = _hospede;
            Quarto = _quarto;
            QuantidadeHospedes = _quantidadehospede;
            Noites = _noite;
        }
        public void AdicionarConsumo(Consumo ConsumoAtual){
            if (!Ativa)
                throw new InvalidOperationException("A hospedagem ja foi encerrada.");
            if (ConsumoAtual == null)
                throw new ArgumentException("Informe o consumo.");
            _consumos.Add(ConsumoAtual);
        }
        public void Encerrar(){
            if (!Ativa)
                throw new InvalidOperationException("A hospedagem foi encerrada.");

            Ativa = false;

        }
        public decimal CalcularValorDiarias() {
            return Quarto.CalcularValorHospedagem(Noites, QuantidadeHospedes);
        }
        public decimal calcularvalorConsumo(){
            decimal total = 0m;

            foreach(Consumo consumo in _consumos ){
                total = total + consumo.Subtotal;

            }
            return total;
        }
        public decimal calcularValorTotal(){
            return CalcularValorDiarias() + calcularvalorConsumo(); 

        }
    }
}
