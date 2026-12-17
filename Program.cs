using System;
using System.Text;

namespace laba2
{
    class Program
    {
        static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Console.WriteLine("1 - записать контакты");
            Console.WriteLine("2 - показать таблицу");
            Console.WriteLine("3 - поменять файл");
            Console.Write("Выбери номер: ");

            string vibor = Console.ReadLine();

            if (vibor == "1")
            {
                WriteContacts.Run();
            }
            else if (vibor == "2")
            {
                ShowTable.Run();
            }
            else if (vibor == "3")
            {
                ChangeFile.Run();
            }
            else
            {
                Console.WriteLine("Нет такого номера");
            }

            Console.ReadKey();
        }
    }
}
