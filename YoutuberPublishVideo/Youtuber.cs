using Subject練習;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YoutuberPublishVideo
{
    public class Youtuber
    {
        //HW: 完成多個Channel的訂閱
        //提示: 可以參考Pos點餐機，你需要先將 Channels 放到 comboBobx裡面 (DataSource, 參考POS點餐機 Form1.cs 78&79行)
        //但同一時間還是只單純操作一個Channel去選擇訂閱，或者發布影片到指定Channel(comboBox1.SelectedValue,參考POS點餐機 Form1.cs 229行)
        public List<Channel> Channels { get; set; } = new List<Channel>();

        //public void UploadVideo(string title, string description)
        //{
        //    Channels.Publish(title, description);
        //}

        public Youtuber()
        {
            Channels.Add(new Channel("老高與小茉"));
            Channels.Add(new Channel("BOOG"));
            Channels.Add(new Channel("1+1"));
            Channels.Add(new Channel("Apple"));
            Channels.Add(new Channel("Samsung"));
            Channels.Add(new Channel("PlayStation"));
        }

    }
}
