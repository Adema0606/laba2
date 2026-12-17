using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace laba2
{
    class ChangeFile
    {
        public static void Run()
        {
            Console.Write("Старый файл: ");
            string oldFile = Console.ReadLine();

            Console.Write("Кодировка: ");
            string kod = Console.ReadLine();

            Console.Write("Новый разделитель: ");
            string sep = Console.ReadLine();

            Console.Write("Новый файл: ");
            string newFile = Console.ReadLine();

            Encoding enc = Encoding.UTF8;
            if (kod == "1251")
            {
                enc = Encoding.GetEncoding("windows-1251");
            }

            string[] stroki = File.ReadAllLines(oldFile, Encoding.UTF8);
            string[] novye = new string[stroki.Length];

            for (int i = 0; i < stroki.Length; i++)
            {
                novye[i] = stroki[i].Replace(";", sep);
            }

            File.WriteAllLines(newFile, novye, enc);
            Console.WriteLine("Готово");
        }
    }
}


