using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto2703
{
    public class Bicicleta: Transporte, IVeiculo
    {
        public void mover()
        {
            Console.WriteLine("A bicicleta está em movimento!");
        }

        public override void calcularTempoViagem(double distancia)
        {
            double tempoViagem = distancia / 20;
            Console.WriteLine(tempoViagem);
        }

    }
}
