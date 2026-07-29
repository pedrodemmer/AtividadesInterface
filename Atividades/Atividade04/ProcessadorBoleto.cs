using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade04
{
    internal class ProcessadorBoleto : IProcessadorPagamento
    {
        public void ProcessadorPagamento(double valor)
        {
            Console.WriteLine("[BOLETO] Gerando código de barras");
            Console.WriteLine("||||||||||||||||||||||||||||||||||||||||||");
            Console.WriteLine("| ||| || || | | || | || ||| || | || ||| |");
            Console.WriteLine("||||||||||||||||||||||||||||||||||||||||||");
            Console.WriteLine();
            Console.WriteLine($"Processando pagamento de R$ {valor} com boleto bancário.");
        }

        public void CancelarPagamento()
        {
            Console.WriteLine("Cancelando pagamento com boleto bancário.");
        }
    }
}
