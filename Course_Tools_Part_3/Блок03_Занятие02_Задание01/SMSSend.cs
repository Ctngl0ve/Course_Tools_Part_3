
namespace Блок03_Занятие02_Задание01
{
    public class SMSSend : Send
    {
        public void Send(string to, string message)
        {
            // Симуляция отправки sms
            Console.WriteLine($"SMS для {to}: {message}");
        }
    }
}
