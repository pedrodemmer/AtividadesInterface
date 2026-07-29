using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade06
{
    internal class NotificadorEmail : INotificador
    {


        public void EnviarMensagem(string destinatario, string mensagem)
        {
            Console.WriteLine($"Enviando e-mail para {destinatario}: {mensagem}");
        }
    }
}
