using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace VehicleManager
{
    class Veiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Id { get; private set; }

        private int ano;
        public int Ano
        {
            get { return ano; }
            set
            {
                if (value < 1900) {  ano = value; }
            }

        }
        private int multas;
        public int Multas
        {
            get { return multas; }
            set
            {
                if (value >= 0) { multas = value; }
            }

        }

        public Veiculo(string marca, string modelo, int ano, int id, int multas)
        {
            Marca = marca;
            Modelo = modelo;
            Ano = ano;
            Id = id;
            Multas = multas;
        }
        public virtual string GetInformacoes()
        {
            return
                $"\nMarca............... {Marca}\n" +
                $"Modelo.............. {Modelo}\n" +
                $"Ano................. {Ano}\n" +
                $"ID.................. {Id}\n" +
                $"Multas.............. {Multas}\n";
        }

        public void PerguntasCad()
        {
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

            }

    }
}
