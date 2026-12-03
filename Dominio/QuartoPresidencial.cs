namespace PousadaRecanto.Dominio
{
    internal class QuartoPresidencial: Quarto{
        private const int HospedesIncluso = 2;
        private const decimal ValorHospedesExtrasPorNoites = 80m;
        private const int NoiteparaDescontos = 5;
        private const decimal PercentualDesconto = 0.10m;

        public QuartoPresidencial(int _numero, decimal _valorDiaria) : base(_numero, _valorDiaria) { }
        public override string Tipo => "Presidencial";
        public override int CapacidadeMaxima => 4;

        public override decimal CalcularValorHospedagem(int _noites, int _quantidadeH){
            decimal valorFinal;
            decimal valorBase = base.CalcularValorHospedagem(_noites, _quantidadeH);

            int HospedesExtras = _quantidadeH - HospedesIncluso;

            if(HospedesExtras > 0){
                valorFinal = valorBase + (HospedesExtras * ValorHospedesExtrasPorNoites * _noites);
            }
            else{
                valorFinal = valorBase;
            }

            if(_noites >= NoiteparaDescontos) {
                valorFinal = valorFinal - (valorFinal * PercentualDesconto);
            }
            return valorBase;
        }
    }
}
