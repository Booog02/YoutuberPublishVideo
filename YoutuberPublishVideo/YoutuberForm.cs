using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace YoutuberPublishVideo
{
    public partial class YoutuberForm : Form
    {
        Youtuber Youtuber;
        public YoutuberForm(Youtuber youtuber)
        {
            InitializeComponent();
            this.Youtuber = youtuber;

            cmbChannels.DataSource = this.Youtuber.Channels;
            cmbChannels.DisplayMember = "ChannelName";
        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            Channel selectedChannel = cmbChannels.SelectedItem as Channel; //?

            if (selectedChannel == null)
            {
                MessageBox.Show("請選擇一個頻道！");
                return;
            }
            string title = txtTitle.Text;
            selectedChannel.Publish(title, txtDescription.Text);
            NotificationEvent message = new NotificationEvent();
            message.senderType = SenderType.Youtuber;
            message.Title = txtTitle.Text;
            message.Description = txtDescription.Text;
            MessageHandler.Publish(SenderType.Youtuber, $"{selectedChannel.ChannelName} 發布了新影片：{title}");
            //this.Youtuber.UploadVideo(txtTitle.Text, txtDescription.Text);
            txtTitle.Clear();
            txtDescription.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
