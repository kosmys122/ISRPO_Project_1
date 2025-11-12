using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_Project_1
{
    internal class Player
    {
        public string Name;
        public int Bees = 1;
        static int LevelBees = 1;
        private int Honey = 0;
        int BackPack = 0;
        int EX = 0;
        public Player(string Name) { this.Name = Name; }
        public async Task Farm(int time)
        {
            while (time != 0)
            {
                await Task.Delay(2000);
                if (BackPack >= LevelBees * 1000)
                {
                    BackPack = LevelBees * 1000;
                    Console.WriteLine("Рюкзак заполнен!");
                }
                else
                {
                    Console.WriteLine("Происходит ЖЁСТКИЙ фарминг.");
                    BackPack += 200 + 10 * (LevelBees*Bees);
                    EX += 30;
                    if (BackPack >= LevelBees * 1000)
                    {
                        BackPack = LevelBees * 1000;
                    }
                }
                time--;
            }
        }
        public async Task Sell()
        {
            await Task.Delay(6000);
            Honey += BackPack;
            BackPack = 0;
            Console.WriteLine("Рюкзак разгружен!");
        }
        public void LevelApp()
        {
            if (EX >= 100)
            {
                LevelBees++;
                EX = 0;
                Console.WriteLine($"Игрок {Name} получил {LevelBees} уровень!");
            }
            else
            {
                Console.WriteLine("Недостаточно опыта!");
            }
        }
        public void BuyBee()
        {
            if (Honey >= 1000)
            {
                Honey -= 1000;
                Bees++;
                Console.WriteLine($"Игрок {Name} купил новую пчелу!");
            }
            else
            {
                Console.WriteLine("Недостаточно мёда.");
            }
        }
        public void Statistika()
        {
            Console.WriteLine($"Имя игрока {Name}, Количество пчёл {Bees}, Уровень пчёл {LevelBees}, Мёд {Honey}, Мёда в рюкзаке {BackPack}, Опыта {EX}.");
        }
    }
}
