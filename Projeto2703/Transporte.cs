using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto2703
{
    public abstract class Transporte
    {
        //Método concreto
        public void exibirTipo()
        {
            Console.WriteLine($"O transporte é:{ this.GetType().Name}");
        }

        //Método abstrato
        public abstract void calcularTempoViagem(double distancia);
      
    }
}
