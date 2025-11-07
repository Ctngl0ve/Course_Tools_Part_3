
namespace Блок03_Занятие02_Задание01
{
    public class NotificationService
    {
        private readonly Send _sender;
        private readonly Log _log;

        public NotificationService(Send sender, Log log)
        {
            _sender = sender;
            _log = log;
        }

        public void SendNotification(string message, string recipient)
        {
            // Логика подготовки уведомления
            string formattedMessage = $"Уведомление: {message}";
            _sender.Send(recipient, formattedMessage);
            _log.WriteText(message, recipient);
        }
    }
}
