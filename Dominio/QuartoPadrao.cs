namespace PousadaRecanto.Dominio
{
    internal class QuartoPadrao : Quarto {
        public QuartoPadrao(int _numero, decimal _valorDiaria) : base(_numero, _valorDiaria) { }

        public override string Tipo => "Padrão";
        public override int CapacidadeMaxima => 2;
    }
    
}
