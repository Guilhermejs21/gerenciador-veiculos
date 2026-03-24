using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace VehicleManager
{
    class Moto : Veiculo
    {
        public string Cor { get; set; }
        public Moto(string marca, string modelo, int ano, int id, int multas, string cor) : base(marca, modelo, ano, id, multas)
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
