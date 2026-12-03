using PousadaRecanto.Aplicacao;
using PousadaRecanto.Apresentacao;
using PousadaRecanto.Dominio;
using System;
using System.Globalization;
using System.Text;

namespace PousadaRecanto{
    internal class Program
    {
        static void Main(string[] args) {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");


            GerenciadorPousada gerenciadorGeral = new GerenciadorPousada();
            DadosIniciais.Carregar(gerenciadorGeral);

            MenuConsole menuConsole = new MenuConsole(gerenciadorGeral);
            menuConsole.Executar();

            /*try
            {
                Console.WriteLine("Digite um número");
                int idade = int.Parse(Console.ReadLine());
                int doideira = 20 / idade;

                if (idade <= 0)
                    throw new InvalidOperationException("Sua idade não pode ser menor que 0");
            }
            catch (Exception e){
                Console.WriteLine("Ocorreu um erro, tente novamente");
            }
            Console.WriteLine("Fim do programa");
            
            QuartoPadrao quartoPadrao1 = new QuartoPadrao(101, 50m);
            QuartoPadrao quartoPadrao2 = new QuartoPadrao(102, 75m);

            QuartoLuxo quartoLuxo1 = new QuartoLuxo(201, 80);
            QuartoLuxo quartoLuxo2 = new QuartoLuxo(202, 120);

            QuartoPresidencial quartoPresidencial1 = new QuartoPresidencial(501, 200);
            QuartoPresidencial quartoPresidencial2 = new QuartoPresidencial(502, 300);

            quartoPadrao1.Ocupar();
            quartoPadrao2.Ocupar();

            quartoLuxo1.Ocupar();
            quartoPresidencial1.Ocupar(); */
        }
    }
}
