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
            Console.WriteLine("2 - Listar Quartos disponíveis");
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
                    BuscarDisponiveis();
                    break;
                case "3":
                    SimularOrcamento();
                    break;
                case "4":
                    RealizarCheckIn();
                    break;
                case "5":
                    RegistrarConsumo();
                    break;
                case "6":
                    RealizarCheckOut();
                    break;
                case "7":
                    ConcluirLimpeza();
                    break;
                case "8":
                    ListarHospedagemAtiva();
                    break;
                case "9":
                    ConsutarFaturamento();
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


        private void BuscarDisponiveis() {
            int hospedes = LerInteiro("Quantidade de hospedes: ");

            List<Quarto> disponiveis = Gerenciador.ListarQuartoDisponiveis(hospedes);
            if (disponiveis.Count == 0)
                Console.WriteLine("Nenhum quarto disponível para esse grupo.");
            else
                ExibirQuartos(disponiveis);
        }


        private void SimularOrcamento() {
            int numero = LerInteiro("Número do quarto: ");
            int hospedes = LerInteiro("Quantidade de hóspedes: ");
            int noites = LerInteiro("Quantidade de noites: ");

            decimal valorEstimado = Gerenciador.SimularValor(numero, hospedes, noites);
            Console.WriteLine($"Valor estimado da hospedagem: {valorEstimado:C}");
        }

         
        private void RealizarCheckIn() {
            int numero = LerInteiro("Número do quarto: ");
            string nome = LerTexto("Nome do hóspede responsável: ");
            string cpf = LerTexto("Digite seu CPF (Somente números): ");
            string telefone = LerTexto("Digite seu Telefone: ");
            int qtdPessoas = LerInteiro("Quantidade de hóspedes: ");
            int noite = LerInteiro("Quantidade de noites: ");


            Hospede hospede = new Hospede(nome, cpf, telefone);
            Hospedagem hospedagem = Gerenciador.RealizarCheckin(numero, hospede, qtdPessoas, noite);

            decimal diaria = hospedagem.CalcularValorDiarias();
            Console.WriteLine($"\n Check in realizar para {hospede.Nome}");
            Console.WriteLine($"Valor previsto das diárias: {diaria:C}");
        
        }

        private void RegistrarConsumo() {
            int numero = LerInteiro("Número do quarto: ");
            string descricao = LerTexto("Descrição do item: ");
            decimal valor = LerDecimal("Valor unitário: ");
            int quantidade = LerInteiro("Quantidade: ");

            Gerenciador.RegistrarConsumo(numero, descricao, valor, quantidade);
            Console.WriteLine($"\nConsumo registrado com sucesso.");
           
        }


        private void ExibirExtrato(Hospedagem h) {
            Console.WriteLine($"\nExtrato Quarto {h.Quarto.Numero}");
            Console.WriteLine($"Hóspede: {h.Hospede.Nome} (CPF {h.Hospede.Cpf})");
            Console.WriteLine($"Aconchegados: {h.QuantidadeHospedes} | Noites: {h.Noites}");
            Console.WriteLine($"Diária: {h.CalcularValorDiarias():C}");

            Console.WriteLine("Consumos: ");
            if (h.Consumos.Count == 0)
                Console.WriteLine("(nenhum)");

            foreach(Consumo c in h.Consumos) 
                Console.WriteLine($"{c.Quantidade} x {c.Descricao} x {c.ValorUnitario:C} = {c.Subtotal:C}");

            Console.WriteLine($"Total de consumo: {h.calcularvalorConsumo():C}");
            Console.WriteLine($"\nTOTAL GERAL: {h.calcularValorTotal():C}");
        }

        private void RealizarCheckOut() {
            int numero = LerInteiro("Número do quarto: ");
            Hospedagem hospedagem = Gerenciador.RealizarCheckOut(numero);
            ExibirExtrato(hospedagem);

        }

        private void ConcluirLimpeza() {
            int numero = LerInteiro("Número do quarto: ");
            Gerenciador.ConcluirLimpeza(numero);
            Console.WriteLine($"Quarto {numero} liberado e disponivel");
        }

        private void ListarHospedagemAtiva() {
            List<Hospedagem> ativas = Gerenciador.ListarHospedagensAtivas();

            if(ativas.Count == 0) {
                Console.WriteLine("Nenhuma hospedagem ativa no momento.");
                return;
            }
            foreach (Hospedagem h in ativas) {
                Console.WriteLine($"Quarto {h.Quarto.Numero} | {h.Hospede.Nome} | {h.Noites} noites | Parsial: {h.calcularValorTotal():C}.");

            }
        }


        private void ConsutarFaturamento() {
            decimal faturamento = Gerenciador.CalcularFaturamento();
            Console.WriteLine($"Faturamento total: {faturamento:C}");
        }
        

        private string LerTexto(string rotulo) {
            Console.Write(rotulo);
            string texto = Console.ReadLine();
            return texto == null ? "" : texto.Trim();
        }

        private int LerInteiro(string rotulo) {
            while (true) {
                if (int.TryParse(LerTexto(rotulo), out int valor))
                    return valor;
                Console.WriteLine("Digite um número inteiro válido. ");
              
            }
        }

        private decimal LerDecimal(string rotulo) {
            while (true) {
                if (decimal.TryParse(LerTexto(rotulo), out decimal valor))
                    return valor;

                Console.WriteLine("Digite um número válido (ex: 5, 90).");
            }
        }
    }
}
