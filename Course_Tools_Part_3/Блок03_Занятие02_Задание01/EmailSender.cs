
namespace Блок03_Занятие02_Задание01
{
    public class EmailSender : Send
    {
        public void Send(string to, string message)
        {
            // Симуляция отправки email
            Console.WriteLine($"Email для {to}: {message}");
        }

    }
}
