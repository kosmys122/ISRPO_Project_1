using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_Project_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player kosmys = new Player("kosmys");
            Console.WriteLine("=== Добро пажаловать в Bee Swarm Simulator ===");
            Console.WriteLine("---Выберите функцию---");
            Console.WriteLine("1) Купить пчелу.");
            Console.WriteLine("2) Фармить на поле.");
            Console.WriteLine("3) Сдать мёд.");
            Console.WriteLine("4) Левел ап.");
            Console.WriteLine("5) Посмотреть статистику.");
            while (true)
            {
                Console.Write("Введите номер функции: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        kosmys.BuyBee();
                        break;
                    case "2":
                        Console.Write("Введите сколько секунд вы будете фармить ");
                        kosmys.Farm(int.Parse(Console.ReadLine()));
                        break;
                    case "3":
                        kosmys.Sell();
                        break;
                    case "4":
                        kosmys.LevelApp();
                        break;
                    case "5":
                        kosmys.Statistika();
                        break;
                }
            }
        }
    }
}
