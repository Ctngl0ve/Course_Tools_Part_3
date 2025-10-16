using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Блок03_Занятие02_Задание01
{
    internal class FileLogger : Log
    {
        public void WriteText(string message, string recipient)
        {
            File.WriteAllText("log.txt", $"Отправлено уведомление для {recipient}");
        }
    }
}
