using PousadaRecanto.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Aplicacao {
    internal class DadosIniciais {
        public static void Carregar(GerenciadorPousada gerenciador) {
            gerenciador.CadastrarQuarto(new QuartoPadrao(101, 150m));
            gerenciador.CadastrarQuarto(new QuartoPadrao(102, 150m));

            gerenciador.CadastrarQuarto(new QuartoLuxo(201, 270m));
            gerenciador.CadastrarQuarto(new QuartoLuxo(202, 270m));

            gerenciador.CadastrarQuarto(new QuartoPresidencial(301, 480m));
            gerenciador.CadastrarQuarto(new QuartoPresidencial(302, 480m));
        }
    }
}
