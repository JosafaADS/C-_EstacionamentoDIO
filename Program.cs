// See https://aka.ms/new-console-template for more information

using estacionamento_projeto.Models; // Esse é o "endereço" das suas classes
List<Funcionario> f = new List<Funcionario>();
List<Operacoes> o = new List<Operacoes>();
List<Veiculos> v = new List<Veiculos>();


Console.Clear();
while (true)
{
    Console.WriteLine("\n####### SISTEMA CONTROLE ESTACIONAMENTO ###########");
    Console.WriteLine("---(1) Iniciar o Dia---");
    Console.WriteLine("---(2) Encerrar Sistema");

    if (!int.TryParse(Console.ReadLine(), out int optMenuInicio)) continue;
    if (optMenuInicio == 2) break;

    if (optMenuInicio == 1)
    {
        Console.WriteLine("Digite o Valor da Hora Inicial: ");
        string horaInicial = Console.ReadLine();

        Console.WriteLine("Digite quanto vai ser Valor Hora Adicional: ");
        string horaAdicional = Console.ReadLine();


        Console.Clear();
        Console.WriteLine("\n####### SISTEMA CONTROLE ESTACIONAMENTO #######\n\n");
        bool voltaInicioSistema = false;
        while (!voltaInicioSistema)
        {
            Console.WriteLine("++++ Menu Funcionário ++++");
            Console.WriteLine("++(1) Login (Iniciar Sistema)");
            Console.WriteLine("++(2) Cadastrar Funcionário");
            Console.WriteLine("++(3) Excluir Funcionário");
            Console.WriteLine("++(4) Listar Funcionários");
            Console.WriteLine("++(5) Voltar ao Menu Principal");

            if (!int.TryParse(Console.ReadLine(), out int optMenuFunc)) continue;

            Console.Clear();
            Console.WriteLine("\n####### SISTEMA CONTROLE ESTACIONAMENTO #######\n\n");
            

            switch (optMenuFunc)
            {
                case 1:
                    {
                        Console.WriteLine("\n##Digite o Id do Funcionario: ");
                        int idFunc = Convert.ToInt32(Console.ReadLine());

                        foreach (Funcionario funcionario in f)
                        {
                            if (funcionario.GetId() == idFunc)
                            {
                                Console.Clear();
                                Console.WriteLine("\n####### SISTEMA CONTROLE ESTACIONAMENTO #######\n\n");


                                bool sairVeiculos = false;
                                while (!sairVeiculos)
                                {
                                    Console.WriteLine($"\n--- Logado: {funcionario.GetNome()} ---");
                                    Console.WriteLine("---(1) Cadastrar Veiculo");
                                    Console.WriteLine("---(2) Remover Veiculo");
                                    Console.WriteLine("---(3) Listar Veiculos");
                                    Console.WriteLine("---(4) Deslogar");

                                    
                                    if (!int.TryParse(Console.ReadLine(), out int optMenuVeiculos)) continue;

                                    Console.Clear();
                                    Console.WriteLine("\n####### SISTEMA CONTROLE ESTACIONAMENTO #######\n\n");

                                    switch (optMenuVeiculos)
                                    {
                                        case 1: 
                                            {
                                                Console.WriteLine("Digite o Nome do Cliente: ");
                                                string nomeCliente = Console.ReadLine();

                                                Console.WriteLine("Digite a Placa do veiculo a Entrar: ");
                                                string placaVeiculo = Console.ReadLine();

                                                var novaEntrada = o.FirstOrDefault(op => op.GetAtendente() == funcionario);

                                                var operacaoExistente = o.FirstOrDefault(op => op.GetAtendente()?.GetId() == funcionario.GetId());

                                                if (operacaoExistente != null) {
                                                    operacaoExistente.cadVeiculo(nomeCliente, placaVeiculo);
                                                } else {
                                                    var novaOp = new Operacoes(Convert.ToDecimal(horaInicial), Convert.ToDecimal(horaAdicional), funcionario);
                                                    novaOp.cadVeiculo(nomeCliente, placaVeiculo);
                                                    o.Add(novaOp);
                                                    v.Add(novaOp.GetVeiculo());
                                                }

                                                break;
                                            }
                                        case 2: 
                                            {
                                                Console.WriteLine("Digite a Placa do Veiculo de saída: ");
                                                string placaVeiculo = Console.ReadLine();

                                                
                                                Console.Clear();
                                                Console.WriteLine("\n####### SISTEMA CONTROLE ESTACIONAMENTO #######\n\n");

                                                bool removido = false;

                                                foreach (var operacoes in o)
                                                {
                                                    string resultado = operacoes.removerVeiculo(placaVeiculo);
                                                    if (resultado.StartsWith("Sucesso"))
                                                    {
                                                        Console.WriteLine("Veiculo\n\n" +
                                                                                        "Hora entrada: " + operacoes.GetVeiculo().GetEntrada() + "\n\n" +
                                                                                        "Nome Cliente: " + operacoes.GetVeiculo().getNomeCliente() + "\n" + 
                                                                                        "Placa Veiculo: " + operacoes.GetVeiculo().getPlaca() + "\n\n"+
                                                                                        "Hora saída: " + operacoes.GetVeiculo().GetSaida() + "\n\n" + 
                                                                                        "Total: " + operacoes.GetVeiculo().GetValorTotal().ToString("C2"));
                                                        Console.WriteLine("Veiculo removido com sucesso!!");
                                                        removido = true;
                                                        break;
                                                    }
                                                }

                                                if(!removido) Console.WriteLine("Veiculo nao encontrado");

                                                
                                                break;
                                            }
                                        case 3:
                                            {
                                                Console.WriteLine("**Lista de Veiculos no Patio** \n\n");
                                                foreach (var operacoes in o)
                                                {
                                                    operacoes.listaVeiculos();
                                                }
                                                break;
                                            }
                                        case 4: 
                                            {
                                                sairVeiculos = true; // Sai do menu de veículos
                                                break;
                                            }
                                        default:
                                            {
                                                sairVeiculos = true;
                                                break;
                                            }
                                    }
                                }
                            }
                        }
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("--Digite o nome do Funcionario: ");
                        string nome = Console.ReadLine();
                        
                        f.Add(new Funcionario(f.Count + 1, nome));
                        Console.WriteLine("Funcionário cadastrado!");

                        Console.Clear();
                        Console.WriteLine("\n####### SISTEMA CONTROLE ESTACIONAMENTO #######\n\n");
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("--Digite o Id do Funcionario a excluir: ");
                        string id = Console.ReadLine() ??  "";

                         var buscaFuncionario = f.FirstOrDefault(func => func.GetId() == Convert.ToInt32(id));
                        
                        if (buscaFuncionario != null)
                        {
                            
                            Console.WriteLine("Funcionario ID: " + buscaFuncionario.GetId() + "  ||  Nome: " + buscaFuncionario.GetNome() + "Removido com Sucesso!");
                            f.Remove(buscaFuncionario);
                        }
                        break;
                    }

                case 4:
                    {
                        foreach (Funcionario funcionario in f)
                            Console.WriteLine($"ID: {funcionario.GetId()} | Nome: {funcionario.GetNome()}");
                        break;
                    }
                case 5:
                    {
                        voltaInicioSistema = true; 
                        break;
                    }
                default:
                    {
                        voltaInicioSistema = true;
                        break;
                    }
            }
        }
    }
}