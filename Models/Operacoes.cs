
using System;
using System.Collections.Generic;
using System.Linq;

namespace estacionamento_projeto.Models
{
    public class Operacoes
    {
        
        private decimal ValorHoraInicial;

        private decimal ValorHoraAdicional;
        private Funcionario? Atendente;

        private Veiculos? Veiculo;
        private List<Veiculos> v = new List<Veiculos>();
        private List<Funcionario> f = new List<Funcionario>();

        public Operacoes(){}
        public Operacoes(decimal valorHoraInicial, decimal valorHoraAdicional, Funcionario atendente)
        {
            this.ValorHoraInicial = valorHoraInicial;
            this.ValorHoraAdicional = valorHoraAdicional;
            this.Atendente = atendente;            
        }

        

        public Funcionario? GetAtendente()
        {
            return this.Atendente;
        }
        public void SetValorHoraInicial(decimal valorHoraInicial)
        {
            this.ValorHoraInicial = valorHoraInicial;
        }
        public void setValorHoraAdicional(decimal valorHoraAdicional)
        {
            this.ValorHoraAdicional = valorHoraAdicional;
        }

        public void cadVeiculo(string nomeCliente, string placaVeiculo)
        {
            Veiculo = new Veiculos(this.Atendente, nomeCliente, placaVeiculo);
            v.Add(Veiculo);
        }

        public Veiculos GetVeiculo()
        {
            return this.Veiculo;
        }

        public void listaVeiculos()
        {
            foreach (Veiculos veiculo in v)
            {
                Console.WriteLine("############################################################");
                Console.WriteLine("Atendente -> Id: " + veiculo.getFuncionarios().GetId() + "   ||  Funcionario: " + veiculo.getFuncionarios().GetNome());
                Console.WriteLine("Hora Entrada:" + veiculo.GetEntrada());
                Console.WriteLine("Nome Cliente: " + veiculo.getNomeCliente() + "   ||   Placa Veiculo: " + veiculo.getPlaca());    
                                    
                if (veiculo.GetSaida() != null)
                {
                    Console.WriteLine("Hora Saida: " + veiculo.GetSaida());
                    Console.WriteLine("Valor Total: " + veiculo.GetValorTotal().ToString("C2"));
                    Console.WriteLine("############################################################\n\n");
                }
                else
                {
                    Console.WriteLine("Hora Saida: VEICULO AINDA NO PATIO");
                    Console.WriteLine("############################################################\n\n");
                }
                    

                
                
            }
        }

        public string removerVeiculo(string placaVeiculo)
        {
            var veiculoEncontrado = v.FirstOrDefault(x => x.getPlaca() == placaVeiculo);

            if (veiculoEncontrado != null)
            {
                veiculoEncontrado.SetSaida();

                
                TimeSpan tempo = veiculoEncontrado.GetSaida().Value - veiculoEncontrado.GetEntrada();

                
                int horasCobradas = (int)Math.Ceiling(tempo.TotalHours);
                
                if (horasCobradas < 1) horasCobradas = 1;

                decimal total = this.ValorHoraInicial + ((horasCobradas - 1) * this.ValorHoraAdicional);
                
                veiculoEncontrado.SetValorTotal(total);

                this.Veiculo = veiculoEncontrado;
                
                return $"Sucesso|{total:C2}|{horasCobradas}";                
            }    
            return "Veiculo nao encontrado";
        }
    }
}