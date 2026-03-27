using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EWallet
{
    public partial class ProfileControl : UserControl
    {
        public event EventHandler LoginRequested;
        private Users _user;

        public ProfileControl()
        {
            InitializeComponent();
        }

        public ProfileControl(Users user)
        {
            InitializeComponent();
            _user = user;

            Logout.BackColor = Color.Transparent;
            Logout.LinkColor = Color.Transparent;
            Logout.ActiveLinkColor = Color.Transparent;
            Logout.VisitedLinkColor = Color.Transparent;
            Logout.LinkBehavior = LinkBehavior.NeverUnderline;
            Logout.TabStop = false;

            Changes.BackColor = Color.Transparent;
            Changes.LinkColor = Color.Transparent;
            Changes.ActiveLinkColor = Color.Transparent;
            Changes.VisitedLinkColor = Color.Transparent;
            Changes.LinkBehavior = LinkBehavior.NeverUnderline;
            Changes.TabStop = false;
        }

        private void ProfileControl_Load(object sender, EventArgs e)
        {
            if (_user == null) return;
            label1.Text = _user.FirstName;
            label2.Text = _user.LastName;
            label3.Text = _user.Password;
        }

        private void Logout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Changes_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("gikapoy pako here na part");
        }
    }
}
