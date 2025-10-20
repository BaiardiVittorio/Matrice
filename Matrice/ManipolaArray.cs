using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matrice
{
    internal class ManipolaArray
    {
        int[,] matrice = new int[8, 8];
        public void CaricaArray()
        {
            Random rand = new Random();
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    matrice[x, y] = rand.Next(0, 24);
                }
            }
        }
        public void StampaArray()
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Console.Write(matrice[x, y] + "\t");
                }
                Console.WriteLine();
            }
        }

        public int ContaPari()
        {
            int pari = 0;
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    if (matrice[x, y]%2 == 0)
                    {
                        pari += 1;
                        Console.WriteLine("Il valore pari numero ");
                        Console.Write(pari);
                        Console.Write(" è ");
                        Console.WriteLine(matrice[x, y]);
                    }
                }
                
            }
            return pari;
        }
    }
}
