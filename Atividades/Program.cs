using Atividades.Atividade06;
using Atividades.Atividade07;
using Atividades.Atividade09;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Atividade09();
        }

        public static void Atividade06()
        {
            List<INotificador> notificadores = new List<INotificador>();

            notificadores.Add(new NotificadorEmail());                  // I.A
            notificadores.Add(new NotificadorSMS());                    // I.A  
            notificadores.Add(new NotificadorWhatsApp());               // I.A

            string destinatario = "Pedro Henrique";
            string mensagem = "Olá! Esta é uma mensagem de teste.";

            foreach (INotificador notificador in notificadores)
            {
                notificador.EnviarMensagem(destinatario, mensagem);
            }

            Console.ReadKey();
        }

        public static void Atividade07()
        {
            CarrinhosDeCompra carrinho = new CarrinhosDeCompra();
            ProdutoLivro livro = new ProdutoLivro("Livro C#", 80);
            ProdutoEletronico eletronico = new ProdutoEletronico("Fone de Ouvido", 150);
            ProdutoMovel movel = new ProdutoMovel("Mesa", 600);

            carrinho.Itens.Add(livro);
            carrinho.Itens.Add(eletronico);
            carrinho.Itens.Add(movel);

            decimal freteTotal = carrinho.CalcularFreteTotal(50);

            Console.WriteLine();
            Console.WriteLine($"Frete total: R$ {freteTotal:F2}");

            Console.ReadKey();
        }

        public static void Atividade09()
        {
            IImportar importador = new BancodeDados();
            IExportar exportador = new ExportadorPDF();

            Relatorio relatorio = new Relatorio(importador, exportador);
            relatorio.Gerar();

            Console.ReadKey();
        }

    }
}
