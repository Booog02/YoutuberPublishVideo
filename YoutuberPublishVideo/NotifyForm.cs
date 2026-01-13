using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YoutuberPublishVideo
{
    public partial class NotifyForm : Form
    {
        Youtuber youtuber = new Youtuber();
        public NotifyForm()

        {
            InitializeComponent();


            MessageHandler.NotificationHub.Subscribe(notificationEvent =>
            {
                if (notificationEvent.senderType == SenderType.Youtuber)
                {
                    AddMessage(flowLayoutPanel1, notificationEvent.Title + "\n" + notificationEvent.Description);
                }
                else if (notificationEvent.senderType == SenderType.User)
                {
                    AddMessage(flowLayoutPanel2, notificationEvent.Title + "\n" + notificationEvent.Description);
                }


            });
        }


        private void AddMessage(FlowLayoutPanel layoutPanel, string text)
        {
            Label label = new Label();
            label.Width = layoutPanel.Width;
            label.Text = text;

            layoutPanel.Controls.Add(label);

        }


        private void btnUser_Click(object sender, EventArgs e)
        {
            UserForm userForm = new UserForm(youtuber.Channels);
            userForm.Show();
        }

        private void btnYoutuber_Click(object sender, EventArgs e)
        {
            YoutuberForm youtuberForm = new YoutuberForm(youtuber);
            youtuberForm.Show();
        }
    }
}
