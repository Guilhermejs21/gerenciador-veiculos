using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace VehicleManager
{
    class Carro : Veiculo
    {
        public string Cor { get; set; }

        public Carro() : base("0", "0", 0, 0, 0)
        {
            Cor = "0";
        }
        public Carro(string marca, string modelo, int ano, int id, int multas, string cor) : base(marca, modelo, ano, id, multas)
        {
            Cor = cor;
        }

        public override string GetInformacoes()
        {
            return base.GetInformacoes() +
                 $"Cor................. {Cor}\n";
        }
    }
}
