using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array04 = new int[10];
            Random random = new Random();
            for (int i = 0; i < array04.Length; i++) array04[i] = random.Next(0, 3);
            int[] result = array04.Where(i => i != 0).ToArray();
            for (int i = 0; i < array04.Length; i++) Console.Write(array04[i]);
            Console.Write("\n");
            for (int i = 0; i < result.Length; i++) Console.Write($"{result[i]} ");
        }
    }
}
