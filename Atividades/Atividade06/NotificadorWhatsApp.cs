using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade06
{
    internal class NotificadorWhatsApp : INotificador
    {
        public void EnviarMensagem(string destinatario, string mensagem)
        {
            Console.WriteLine($"Enviando WhatsApp para {destinatario}: {mensagem}");
        }
    }
}
