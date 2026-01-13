using Subject練習;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutuberPublishVideo
{
    internal class MessageHandler
    {
        //會放上 MySubject 做為橋樑
        public static MySubject<NotificationEvent> NotificationHub = new MySubject<NotificationEvent>();

        public static void Publish(SenderType senderType, string Message)
        {

            NotificationEvent message = new NotificationEvent();
            message.senderType = senderType;
            message.Description = Message;
            NotificationHub.Next(message);
        }
    }
}
