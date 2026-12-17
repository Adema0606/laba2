using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace laba2
{
    class ShowTable
    {
        public static void Run()
        {
            if (File.Exists("table.csv.txt") == false)
            {
                Console.WriteLine("Нет файла table.csv.txt");
                return;
            }

            string[] stroki = File.ReadAllLines("table.csv.txt", Encoding.UTF8);

            for (int i = 0; i < stroki.Length; i++)
            {
                Console.WriteLine(stroki[i]);
            }
        }
    }
}

