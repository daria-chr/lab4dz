using System;

namespace lab4dz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            string[] items = ["sword", "shield", "potion", "sword", "potion", "potion"];
            foreach (string item in items)
            {
                Console.WriteLine(item);
            }

            //2
            Console.WriteLine();
            int[] scores = [10, 20, 15, 30, 25];
            int sum = 0;
            foreach (int score in scores)
            {
                sum += score;
            }
            Console.WriteLine(sum);

            //3
            Console.WriteLine();
            int[] mas = [1, 2, 7, 2, 5];
            int max=mas[0];
            foreach(int i  in mas)
            { if (i > max) max= i; 
            }
            Console.WriteLine(max);

            //4
            Console.WriteLine();
            int[] nums = [1,2,3,4,5];
            int chet = 0;
            int nechet = 0;
            foreach(int i in nums)
            {
                if (i%2==0) chet++;
                else nechet++;
            }
            Console.WriteLine(chet);
            Console.WriteLine(nechet);

            //5
            Console.WriteLine();
            int[] sec = [120, 95, 110, 105, 100];
            int min=sec[0];
            foreach (int i in sec)
            {
                if (i<min) min= i;
            }
            Console.WriteLine(min);

            //6
            Console.WriteLine();
            string[] res = ["win", "loss", "win", "win", "loss"];
            int win = 0;
            int loss = 0;
            foreach (string i in res)
            {
                if ( i=="win")
                    win++;
                else loss++;
            }
            Console.WriteLine(win);
            Console.WriteLine(loss);

            //7
            Console.WriteLine();
            int[] game = [15, 20, 25, 30, 10];
            int summ = 0;
            foreach (int i in game)
            {
                summ+=i;
            }
            int avg=summ/game.Length;
            Console.WriteLine(avg);

            //8
            Console.WriteLine();
            List<string> list = new List<string> { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == "Ласточка")
                    list[i] = "Кошка";
            }
            foreach(string znach  in list)
            {
                Console.WriteLine(znach);
            }

            //9
            Console.WriteLine();
            List<string> comp= new List<string> {"Garrus", "Tali", "Mordin", "Grunt", "Jack"};
            List<string> role= new List<string> { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };
            for (int i = 0;i < comp.Count; i++)
            {
                Console.WriteLine(role[i] + ":" + comp[i]);
            }
        }
    }
}
