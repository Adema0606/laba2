using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace laba2
{ 
    class WriteContacts
    {
        public static void Run()
        {
            Console.Write("Сколько контактов? ");
            int n = int.Parse(Console.ReadLine());

            string[] massiv = new string[n + 1];
            massiv[0] = "name;contact";

            for (int i = 0; i < n; i++)
            {
                Console.Write("Имя: ");
                string name = Console.ReadLine();

                Console.Write("Контакт: ");
                string contact = Console.ReadLine();

                massiv[i + 1] = name + ";" + contact;
            }

            File.WriteAllLines("contacts.csv", massiv, Encoding.UTF8);
            Console.WriteLine("Файл сохранен");
        }
    }
}
