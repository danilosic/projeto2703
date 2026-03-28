using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto2703
{
    public class Carro: Transporte, IVeiculo
    {
        public void mover()
        {
            Console.WriteLine("O carro está se movendo!");
        }

        public override void calcularTempoViagem(double distancia)
        {
            double tempoViagem = distancia / 100;

            Console.WriteLine(tempoViagem);
        }
    }
}
