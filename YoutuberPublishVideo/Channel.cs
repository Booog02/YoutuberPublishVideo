using Subject練習;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutuberPublishVideo
{
    public class Channel
    {
        public MySubject<Video> channelSubject = new MySubject<Video>();
        public string ChannelName { get; set; }
        //public List<User> SubscribedUsers { get; set; } = new List<User>();

        public Channel(string name)
        {
            this.ChannelName = name;
        }

        public void Publish(string title, string description)
        {

            Video newVideo = new Video();
            newVideo.videoTitle = title;
            newVideo.videoDescription = description;
            channelSubject.Next(newVideo);
        }

        public Subscription<Video> Subscribe(Action<Video> onNext)
        {
            return channelSubject.Subscribe(onNext);
        }
    }
}
