using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade04
{
    internal class ProcessadorPaypal : IProcessadorPagamento
    {
        public void ProcessadorPagamento(double valor)
        {
            Console.WriteLine("Entrando em sua conta do PayPal...");
            Console.WriteLine($"Processando pagamento de R$ {valor} com PayPal.");
        }

        public void CancelarPagamento()
        {
            Console.WriteLine("Cancelando pagamento com PayPal.");
        }
    }
}
