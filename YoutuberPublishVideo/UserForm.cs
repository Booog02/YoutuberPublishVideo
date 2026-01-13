using Subject練習;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace YoutuberPublishVideo
{
    public partial class UserForm : Form
    {
        List<Channel> channels;
        User user;

        Dictionary<string, List<User>> subNotes = new Dictionary<string, List<User>>();
        public UserForm(List<Channel> channels)
        {
            InitializeComponent();
            this.channels = channels;

            cmbChannelList.DataSource = this.channels;
            cmbChannelList.DisplayMember = "ChannelName";
            cmbChannelList.SelectedIndexChanged += cmbChannelList_SelectedIndexChanged;
        }

        private void btnSubscribe_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text;
            //if (string.IsNullOrWhiteSpace(userName))
            //{
            //    MessageBox.Show("請輸入訂閱者姓名");
            //    return;
            //}
            Channel selectedChannel = cmbChannelList.SelectedItem as Channel;
            if (!subNotes.ContainsKey(selectedChannel.ChannelName))
            {
                subNotes.Add(selectedChannel.ChannelName, new List<User>());
            }

            List<User> channelSubscribers = subNotes[selectedChannel.ChannelName];
            user = new User(userName);
            channelSubscribers.Add(user);
            Subscription<Video> subscription = selectedChannel.Subscribe(user.OnReceivedVideo);

            AddSubscriberUI(userName, subscription);

            NotificationEvent message = new NotificationEvent();

            message.senderType = SenderType.User;
            message.Title = "新訂閱者加入";
            message.Description = userName;
            MessageHandler.Publish(SenderType.User, $"{userName} 成功訂閱頻道 {selectedChannel.ChannelName}");
            txtUserName.Clear();

        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            Button clickedBtn = (Button)sender;
            string ubSubBtnName = clickedBtn.Name;
            Subscription<Video> unSubName = (Subscription<Video>)clickedBtn.Tag;
            Channel selectedChannel = cmbChannelList.SelectedItem as Channel;
            if (unSubName != null)
            {
                unSubName.UnSubscribe();
            }

            if (subNotes.ContainsKey(ubSubBtnName))
            {
                subNotes[ubSubBtnName].Remove(user);
            }

            subNameList.Controls.Remove(clickedBtn.Parent);


            NotificationEvent message = new NotificationEvent();

            message.senderType = SenderType.User;
            message.Title = "取消訂閱:";
            message.Description = ubSubBtnName;
            MessageHandler.Publish(SenderType.User, $"{ubSubBtnName} 取消訂閱{selectedChannel.ChannelName}!");
            txtUserName.Clear();

        }
        private void cmbChannelList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Channel selectedChannel = cmbChannelList.SelectedItem as Channel;
            if (selectedChannel == null)
                return;

            subNameList.Controls.Clear();

            if (!subNotes.ContainsKey(selectedChannel.ChannelName))
                return;

            List<User> users = subNotes[selectedChannel.ChannelName];

            foreach (User user in users)
            {
                AddSubscriberUI(user.Name);
            }

        }

        private void AddSubscriberUI(string userName, Subscription<Video> subscription = null)
        {

            FlowLayoutPanel nameList = new FlowLayoutPanel();
            nameList.Width = subNameList.Width;
            nameList.Height = 30;

            Label labName = new Label();
            labName.Text = userName;
            labName.AutoSize = true;

            Button btnCancel = new Button();
            btnCancel.Text = "取消訂閱";
            btnCancel.Width = 80;
            btnCancel.Name = userName;

            if (subscription != null)
            {
                btnCancel.Tag = subscription;
            }

            btnCancel.Click += BtnCancel_Click;

            nameList.Controls.Add(labName);
            nameList.Controls.Add(btnCancel);
            subNameList.Controls.Add(nameList);


        }


        private void btnUnsubscribe_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


    }
}
