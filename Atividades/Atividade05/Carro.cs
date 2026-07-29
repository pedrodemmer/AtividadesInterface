using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade05
{
    internal class Carro : ITransporte
    {
        public void IniciarViagem(string destino)
        {
            Console.WriteLine($"Iniciando viagem de carro para {destino}.");
        }
        public void FinalizarViagem()
        {
            Console.WriteLine("Você foi finalizado no meio da viagem por um caminhão.");
        }
    }
}
