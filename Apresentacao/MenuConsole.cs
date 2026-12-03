using PousadaRecanto.Aplicacao;
using PousadaRecanto.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Apresentacao {
    internal class MenuConsole {
        private GerenciadorPousada Gerenciador;

        public MenuConsole(GerenciadorPousada _gerenciador) {
            Gerenciador = _gerenciador;
        }
        public void Executar() {
            string opcao;
            do {
                ExibirMenu();
                Console.WriteLine("Digite uma opçãp: ");
                opcao = Console.ReadLine();

                try {
                    ExecutarOpcao(opcao);
                } catch (Exception ex) {
                    Console.WriteLine(ex.Message);
                }

                
            } while (opcao != "0");
        }



        private void ExibirMenu() {
            Console.WriteLine("   Pousada Recanto da Serra   ");
            Console.WriteLine("1 - Listar Quartos");
            Console.WriteLine("2 - Listar Quartos disponíveia");
            Console.WriteLine("3 - Simular orçamento");
            Console.WriteLine("4 - Realizar o check-in");
            Console.WriteLine("5 - Registrar consumo");
            Console.WriteLine("6 - Realizar check-out");
            Console.WriteLine("7 - Concluir limpeza de quarto");
            Console.WriteLine("8 - Listar hospedagens ativas");
            Console.WriteLine("9 - Consultar faturamento");
            Console.WriteLine("0 - Sair");
        }
        private void ExecutarOpcao(string opcaoSelecionada) {
            switch (opcaoSelecionada) {
                case "1":
                    ListarQuartos();
                    break;
                case "2":
                    break;
                case "3":
                    break;
                case "4":
                    break;
                case "5":
                    break;
                case "6":
                    break;
                case "7":
                    break;
                case "8":
                    break;
                case "9":
                    break;
                case "0":
                    Console.WriteLine("Até logo!");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
        private void ExibirQuartos(List<Quarto> Quartos) {
            Console.WriteLine("N Tipo  Cap.  Diária Status");
            foreach(Quarto q in Quartos) {
                Console.WriteLine($"{q.Numero} {q.Tipo} {q.CapacidadeMaxima} {q.ValorDiaria} {q.status}");
            }
        }
        private void ListarQuartos() {
            ExibirQuartos(Gerenciador.ListarQuarto());
        }
    }
}
