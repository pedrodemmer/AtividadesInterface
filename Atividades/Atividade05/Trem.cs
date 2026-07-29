using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade05
{
    internal class Trem : ITransporte
    {
        public void IniciarViagem(string destino)
        {
            Console.WriteLine($"O trem está iniciando a viagem para {destino}.");
        }
        public void FinalizarViagem()
        {
            Console.WriteLine("O trem chegou ao destino e a viagem foi finalizada.");
        }
    }
}
