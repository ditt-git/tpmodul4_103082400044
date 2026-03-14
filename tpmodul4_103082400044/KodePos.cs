using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpmodul4_103082400044
{
    enum Kelurahan
    {
        Batununggal,
        Kujangsari,
        Mengger,
        Wates,
        Cijaura,
        Jatisari,
        Margasari,
        Sekejati,
        Kebonwaru,
        Maleer,
        Samoja
    }

    class KodePos
    {
        private int[] tabelKodePos =
        {
        40266,
        40287,
        40267,
        40256,
        40287,
        40286,
        40286,
        40286,
        40272,
        40274,
        40273
    };

        public int getKodePos(Kelurahan kelurahan)
        {
            return tabelKodePos[(int)kelurahan];
        }
    }

    class Program
    {
        static void Main()
        {
            KodePos kp = new KodePos();

            int kode = kp.getKodePos(Kelurahan.Batununggal);

            Console.WriteLine("Kode Pos Batununggal : " + kode);
        }
    }
}
