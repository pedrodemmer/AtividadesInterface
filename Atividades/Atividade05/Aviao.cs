using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade05
{
    internal class Aviao : ITransporte
    {
        public void IniciarViagem(string destino)
        {
            Console.WriteLine($"O avião está decolando para {destino}.");
        }

        public void FinalizarViagem()
        {
            Console.WriteLine("O avião pousou com sucesso e a viagem foi finalizada.");
        }
    }
}
