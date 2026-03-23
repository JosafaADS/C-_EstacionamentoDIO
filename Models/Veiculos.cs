using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estacionamento_projeto.Models
{
    public class Veiculos
    {
        private string NomeCliente;
        private string Placa;
        private DateTime Entrada;
        private DateTime? Saida; // O '?' indica que pode ser nulo (ainda não saiu)
        private decimal ValorTotal;
        private Funcionario Func;

        public Veiculos(){}
         public Veiculos(Funcionario func, string nomeCliente, string placa)
        {
            this.Entrada = DateTime.Now;
            this.Func = func;
            this.NomeCliente = nomeCliente;
            this.Placa = placa;
        }

        public void SetSaida()
        {
            this.Saida = DateTime.Now;
        }
        public DateTime? GetSaida()
        {
            return Saida;
        }

        public void SetValorTotal(decimal valor) => this.ValorTotal = valor;
        public decimal GetValorTotal() => this.ValorTotal;
        public DateTime GetEntrada()
        {
            return this.Entrada;
        }

        public string getNomeCliente()
        {
            return this.NomeCliente;
        }
        public string getPlaca()
        {
            return this.Placa;
        }

        public Funcionario getFuncionarios()
        {
            return this.Func;
        }
        public string getFunc()
        {
            string id = Convert.ToString(this.Func.GetId());
            string nome = this.Func.GetNome();
            return "Funcionario \n \n" + "--Id: " + id + "  ||  Atendente: " + nome;
        }


    }
}