using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PousadaRecanto.Dominio
{
    internal class Hospede{
    public string Nome { get; private set; }
    public string Cpf { get; private set; }
    public string Telefone { get; private set; }

        public Hospede(string _nome, string _cpf, string _telefone){
            if (string.IsNullOrWhiteSpace(_nome) || _nome.Trim().Length < 3)
                throw new ArgumentException("O hóspede deve ter um nome válido!");
            if (!CpfValido(_cpf))
                throw new ArgumentException("O cpf deve ter exatamente 11 digitos");
            Nome = _nome.Trim();
            Cpf = _cpf;
            Telefone = _telefone;
        }
       private bool CpfValido(string _cpf) {
            if (_cpf == null || _cpf.Length != 11)
                return false;
            foreach(char caracter in _cpf){
                if (!char.IsDigit(caracter))
                    return false;
            }
           
            return true;

        }
    }
}
