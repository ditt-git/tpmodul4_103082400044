using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoorMachine
{
    internal class DoorMachine
    {
        enum StatePintu
        {
            Terkunci,
            Terbuka
        }
        class Pintu
        {
            public StatePintu state;

            public Pintu()
            {
                state = StatePintu.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }

            public void BukaPintu()
            {
                state = StatePintu.Terbuka;
                Console.WriteLine("Pintu tidak terkunci");
            }

            public void KunciPintu()
            {
                state = StatePintu.Terkunci;
                Console.WriteLine("Pintu terkunci");
            }
        }
        class Program
        {
            static void Main()
            {
                Pintu pintu = new Pintu();

                pintu.BukaPintu();   // state berubah ke Terbuka
                pintu.KunciPintu();  // state berubah ke Terkunci
            }
        }
    }
}
