using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace progtétel_shj
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tomb = { 3, 5, 2, 8, 1, 9, 4 };
            for (int i = 0; i < tomb.Length; i++)
            {
                Console.WriteLine(tomb[i]);
            }
            int osszeg = 0;
            for (int i = 0; i < tomb.Length; i++)
            {
                osszeg += tomb[i];
            }
            Console.WriteLine($"Összeg:{osszeg}");

            double atlag = osszeg / (double)tomb.Length;
            Console.WriteLine($"Átlag:{atlag}");

            int db = 0;
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] % 2 ==0)
                    db++;                
            }
            Console.WriteLine($"Párosok száma:{db} db");

            //van-e nyolcas?
            bool van8 = false;
            for (int i = 0; i < tomb.Length; i++)
            {
                if (tomb[i] == 8)
                {
                    van8 = true;
                    break;
                }
            }
            if (van8)            
                Console.WriteLine("van 8-as");            
            else
                Console.WriteLine("Nincs 8-as");

            //Max,min
            int max = tomb[0];
            int maxi = 0;
            for (int i = 1; i < tomb.Length; i++)
            {
                if (tomb[i] > max)
                {
                    max = tomb[i]; maxi = i;
                }
                Console.WriteLine($"Max: {max}");
                Console.WriteLine($"Max érték indexe: {maxi}");
            }
            //random fej v. írás
            string[] fevir = new string[100];
            Random rand = new Random();
            for (int i = 0; i < fevir.Length; i++) 
            {
                if (rand.Next(0, 2) == 0)
                    fevir[i] = "Fej";
                else
                    fevir[i] = "Irás";            
            }
            //azonos-e
            string[] azonos= new string[100];
            for (int i = 0; i < fevir.Length; i++)
            {
                if (fevir[i - 1] == fevir[i])
                    azonos[i] = "azonos";            
            }
            for (int i = 0;i < fevir.Length; i++)
            {
                Console.WriteLine($"fevir[i] \t {azonos[i]}");
            }
        }
    }
}
