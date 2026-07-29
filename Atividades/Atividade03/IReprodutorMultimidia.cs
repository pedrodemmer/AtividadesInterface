using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade03
{
    internal interface IReprodutorMultimidia
    {
        void Play();

        void Stop();

        void Pause();

        void AvancarSegundos(int segundos);
    }
}
