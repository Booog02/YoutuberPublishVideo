using Subject練習;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutuberPublishVideo
{
    internal class User
    {
        public string Name { get; set; }
        public User(string name)
        {
            this.Name = name;
        }

        // 這個方法是"被通知的" 也就是當youtuber 發布影片後，channel 會自動呼叫的方法
        public void OnReceivedVideo(Video video)
        {
            MessageHandler.Publish(SenderType.User, $"{Name} 收到新影片:{video.videoTitle}");
        }
    }
}
