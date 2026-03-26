using System;
namespace Praktika2_Switch_18
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите номер дня года: ");
            int dayOfYear = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите номер дня недели, с которого начался год (1-7): ");
            int startDay = Convert.ToInt32(Console.ReadLine());

            int result = (dayOfYear + startDay - 1) % 7;

            if (result == 0)
                result = 7;

            switch (result)
            {
                case 1:
                    Console.WriteLine("Понедельник");
                    break;
                case 2:
                    Console.WriteLine("Вторник");
                    break;
                case 3:
                    Console.WriteLine("Среда");
                    break;
                case 4:
                    Console.WriteLine("Четверг");
                    break;
                case 5:
                    Console.WriteLine("Пятница");
                    break;
                case 6:
                    Console.WriteLine("Суббота");
                    break;
                case 7:
                    Console.WriteLine("Воскресенье");
                    break;
                default:
                    Console.WriteLine("Ошибка ввода");
                    break;
            }

            Console.ReadKey();
        }
    }
}