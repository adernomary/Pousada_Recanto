using System;

namespace PousadaRecanto.Dominio{
    internal class Consumo{
        public string Descricao { get; private set; }
        public decimal ValorUnitario { get; private set; }
        public int Quantidade { get; private set; }

        public decimal Subtotal => Quantidade * ValorUnitario;

        public Consumo(string _descricao, decimal _valorUnitario, int _quantidade) {
            if (string.IsNullOrWhiteSpace(_descricao))
                throw new ArgumentException("A descrição do consumo é obrigatoria.");
            if (_valorUnitario <= 0)
                throw new ArgumentException("O valor unitário deve se maior que zero.");
            if (_quantidade < 1)
                throw new ArgumentException("A quantidade deve ser pelo menos 1.");


            Descricao = _descricao.Trim();
            ValorUnitario = _valorUnitario;
            Quantidade = _quantidade;
        }
    }
}
