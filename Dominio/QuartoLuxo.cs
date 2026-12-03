namespace PousadaRecanto.Dominio
{
    internal class QuartoLuxo : Quarto {
        private const decimal CafeDaManha = 30m;
   public QuartoLuxo(int _numero, decimal _valorDiaria) : base(_numero, _valorDiaria) { }

        public override string Tipo => "Luxo";
        public override int CapacidadeMaxima => 3;
        public override decimal CalcularValorHospedagem(int _noites, int _quantidadeH){
            decimal valorEstadia = base.CalcularValorHospedagem(_noites, _quantidadeH);
            decimal valorCafe = _noites * _quantidadeH * CafeDaManha;
            
            return valorEstadia + valorCafe;
        }
    }
}
