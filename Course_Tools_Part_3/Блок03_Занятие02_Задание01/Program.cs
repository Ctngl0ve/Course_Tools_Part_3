using Microsoft.Extensions.DependencyInjection;
using System;
using System.Runtime.CompilerServices;

namespace Блок03_Занятие02_Задание01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nameOrNumber;

            Console.WriteLine("1 - Уведомления на почту(email), 2 - Уведомления на номер телефона");
            var i = Convert.ToInt32(Console.ReadLine());

            while (!(i == 1) && !(i == 2))
            {
                i = Convert.ToInt32(Console.ReadLine());
            }

            ServiceCollection service = new ServiceCollection();

            service.AddSingleton<Log, FileLogger>();

            if (i == 1)
            {
                Console.WriteLine("Прошу прописать имя почты");
                nameOrNumber = Console.ReadLine();
                service.AddSingleton<Send, EmailSender>();
                service.AddSingleton<NotificationService>();

                ServiceProvider serviceProvider = service.BuildServiceProvider();
                var sendNotif = serviceProvider.GetRequiredService<NotificationService>();
                sendNotif.SendNotification($"Ваш заказ готов", nameOrNumber);
            }
            else if (i == 2)
            {
                Console.WriteLine("Прошу прописать номер телефона");
                nameOrNumber = Console.ReadLine();
                service.AddSingleton<Send, SMSSend>();
                service.AddSingleton<NotificationService>();

                ServiceProvider serviceProvider = service.BuildServiceProvider();
                var sendNotif = serviceProvider.GetRequiredService<NotificationService>();
                sendNotif.SendNotification($"Ваш заказ готов", nameOrNumber);

            }
        }
    }
}
