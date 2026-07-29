using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade09
{
    internal class Relatorio
    {
        private IImportar Importador;
        private IExportar Exportador;

        public Relatorio(IImportar importador, IExportar exportador)
        {
            this.Importador = importador;
            this.Exportador = exportador;
        }

        public void Gerar()
        {
            string dados = Importador.BuscarDados();
            Exportador.Exportar(dados);
        }
    }
}
