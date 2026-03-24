using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ConstrainedExecution;

namespace VehicleManager
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Veiculo> veiculos = new List<Veiculo>();
            Carro Default = new Carro();
            Carro car_ex = new Carro("Toyota", "Corolla", 2020, 1, 2, "Vermelho");
            Carro car_ex2 = new Carro("Fiat", "Uno", 2006, 2, 5, "Cinza");
            veiculos.Add(Default);
            veiculos.Add(car_ex);
            veiculos.Add(car_ex2);

            Console.WriteLine("Bem-vindo ao Gerenciador de Veículos!");
        inicio:
            Console.WriteLine("Qual operação deseja fazer?");
            Console.WriteLine("1 - Cadastrar\n2 - Listar\n3 - Buscar\n4 - Remover\n5 - Atualizar multas\n0 - Sair");
            int opcao = int.Parse(Console.ReadLine());

            while (opcao < 0 || opcao > 5)
            {
                Console.WriteLine("Opção Invaálida!!\nDigite Novamente");
                opcao = int.Parse(Console.ReadLine());
            }
            switch (opcao)
            {
                case 1:
                    {
                        Console.WriteLine("\nQual tipo de veículo deseja cadastrar");
                        Console.WriteLine("1 - Carro\n2 - Moto");
                        int tipo = int.Parse(Console.ReadLine());
                        while (tipo < 0 || tipo > 5)
                        {
                            Console.WriteLine("\nTipo Invaálida!!\nDigite Novamente");
                            tipo = int.Parse(Console.ReadLine());
                        }
                        switch (tipo)
                        {
                            case 1:
                                {
                                    int ii = veiculos.Count + 1;
                                    
                                    Console.WriteLine("\nQual a marca do Veiculo");
                                    string mr = Console.ReadLine();
                                    Console.WriteLine("\nQual o modelo do veiculo?");
                                    string md = Console.ReadLine();
                                    Console.WriteLine("\nQual a cor do veiculo");
                                    string co = Console.ReadLine();
                                    Console.WriteLine("\nQual o ano do veiculo");
                                    int an = int.Parse(Console.ReadLine());
                                    Console.WriteLine("\nQuantas multas tem o veiculo?");
                                    int mt = int.Parse(Console.ReadLine());

                                    Veiculo car = new Carro(mr, md, an, ii, mt, co);
                                    veiculos.Add(car);
                                    Console.WriteLine("Carro cadastrado!");
                                    Console.WriteLine(car.GetInformacoes());
                                    break;

                                }
                            case 2:
                                {
                                    int ii = veiculos.Count + 1;

                                    Console.WriteLine("\nQual a marca do Veiculo");
                                    string mr = Console.ReadLine();
                                    Console.WriteLine("\nQual o modelo do veiculo?");
                                    string md = Console.ReadLine();
                                    Console.WriteLine("\nQual a cor do veiculo");
                                    string co = Console.ReadLine();
                                    Console.WriteLine("\nQual o ano do veiculo");
                                    int an = int.Parse(Console.ReadLine());
                                    Console.WriteLine("\nQuantas multas tem o veiculo?");
                                    int mt = int.Parse(Console.ReadLine());

                                    Veiculo mot = new Moto(mr, md, an, ii, mt, co);
                                    veiculos.Add(mot);
                                    Console.WriteLine("Moto cadastrada!");
                                    Console.WriteLine(mot.GetInformacoes());
                                    break;
                                }
                        }
                        goto inicio;
                    }
                case 2:
                    foreach (Veiculo v in veiculos)
                    {
                        Console.WriteLine(v.GetInformacoes());
                        Console.WriteLine("-----------------------------");
                    }
                    goto inicio;
                case 3:
                    Console.WriteLine("\nA busca é feita através do Id do veículo.");
                    Console.WriteLine("Digite o Id!");
                    int busca = int.Parse(Console.ReadLine());

                    Veiculo enc3 = veiculos.Find(v => v.Id == busca);

                    if (enc3 == null)
                        Console.WriteLine("Veículo não encontrado.");
                    else
                        Console.WriteLine(enc3.GetInformacoes());

                    goto inicio;
                case 4:
                    {
                        Console.WriteLine("\nA remoção é feita a atraves do Id do carro.");
                        Console.WriteLine("Digite o Id!");
                        int rem4 = int.Parse(Console.ReadLine());

                        Veiculo enc4 = veiculos.Find(v => v.Id == rem4);

                        if (enc4 == null)
                        {
                            Console.WriteLine("Veículo não encontrado.");
                            break;
                        }

                        Console.WriteLine(enc4.GetInformacoes());

                        Console.WriteLine("\nTem certeza que quer remover esse veiculo.");
                        Console.WriteLine("Após a remover o veiculo não estara disponível em nosso sistema");
                        Console.WriteLine("Digite (Sim) para comfirmar ou digite (Nao) para cancelar.");
                        string rem41 = Console.ReadLine().ToUpper();

                        switch (rem41)
                        {
                            case "SIM":
                                veiculos.Remove(enc4);
                                Console.WriteLine("\nVeiculo removido com suscesso! \n");
                                break ;

                            case "NÃO":
                            case "NAO":
                                Console.WriteLine("\nOperação cancelada!\n");
                                break ;
                        }
                        goto inicio;
                    }
                case 5:
                    Console.WriteLine("\nA atualização das multas é feita através do Id do veículo.");
                    Console.WriteLine("Digite o Id!");
                    int rem5 = int.Parse(Console.ReadLine());

                    Veiculo enc5 = veiculos.Find(v => v.Id == rem5);

                    if (enc5 == null)
                    {
                        Console.WriteLine("Veículo não encontrado.");
                        break;
                    }

                    Console.WriteLine(enc5.GetInformacoes());

                    Console.WriteLine("\nDigite a nova quantidade de multas:");

                    if (!int.TryParse(Console.ReadLine(), out int novasMultas))
                    {
                        Console.WriteLine("Valor inválido.");
                        break;
                    }

                    enc5.Multas = novasMultas;

                    Console.WriteLine("Multas atualizadas com sucesso!");
                    Console.WriteLine(enc5.GetInformacoes());
                    
                    goto inicio;

                case 0:
                    return;
            }
        }
    }
}
