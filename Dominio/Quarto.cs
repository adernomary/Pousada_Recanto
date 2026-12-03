using System;
namespace PousadaRecanto.Dominio
{
    internal abstract class Quarto  {
        private const int MaximoNoite = 30;
        //atributos
        public int Numero { get; private set; }
        public decimal ValorDiaria { get; private set; }
        public  StatusQuarto status { get; private set; }

        public abstract string Tipo { get; }
        public abstract int CapacidadeMaxima { get; }

        protected Quarto(int _numero, decimal _ValorDiaria){
            if(_numero <= 0)
                throw new ArgumentException("O numero do quarto deve ser maior que 0.");

            if (_ValorDiaria < 0)
                throw new ArgumentException("O valor da diária deve ser 0 ou maior.");

            
            Numero = _numero;
            ValorDiaria = _ValorDiaria;
            status = StatusQuarto.Disponivel;
        }
        public bool ComportaHospedes(int _quantidadeH){
            return _quantidadeH >= 1 && _quantidadeH <= CapacidadeMaxima;
        }

        public void ValidarHospedagem(int _noites, int _quantidadeH){
           if(ComportaHospedes(_quantidadeH) == false)
                throw new ArgumentException("O quarto não funciona com essa capacidade");

            if (_noites < 1 || _noites > MaximoNoite)
                throw new ArgumentException($"O número de noites deve ser entre 1 e {MaximoNoite}");
        }

        public virtual decimal CalcularValorHospedagem(int _noites, int _quantidadeH){
            ValidarHospedagem(_noites, _quantidadeH);
            return ValorDiaria * _noites;
        }
        
        public void Ocupar(){
            if (status != StatusQuarto.Disponivel)
                throw new InvalidOperationException($"O quarto {Numero} não está disponível");
            status = StatusQuarto.Ocupado;
        }
        public void Liberar(){
            if (status != StatusQuarto.Ocupado)
                throw new InvalidOperationException($"O quarto {Numero} não está ocupado");
            status = StatusQuarto.EmLimpeza;
        }
        public void ConcluirLimpez(){
            if (status != StatusQuarto.EmLimpeza)
                throw new InvalidOperationException($"O quarto {Numero} não está em limpeza");
            status = StatusQuarto.Disponivel;
        }
    }
}
