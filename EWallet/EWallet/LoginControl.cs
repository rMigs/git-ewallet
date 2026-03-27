using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EWallet
{

    public partial class LoginControl : UserControl
    {
        public event EventHandler RegistrationRequested;
        public event EventHandler<Users> ProfileRequested;
        public LoginControl()
        {
            InitializeComponent();

            loginButton.Text = "";
            loginButton.BackColor = Color.Transparent;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            loginButton.FlatAppearance.MouseOverBackColor = Color.Transparent;

            loginButton.MouseEnter += loginButton_MouseEnter;
            loginButton.MouseLeave += loginButton_MouseLeave;
            loginButton.Click += loginButton_Click;

            registerLink.BackColor = Color.Transparent;
            registerLink.LinkColor = Color.Transparent;
            registerLink.ActiveLinkColor = Color.Transparent;
            registerLink.VisitedLinkColor = Color.Transparent;
            registerLink.LinkBehavior = LinkBehavior.NeverUnderline;
            registerLink.TabStop = false;
        }

        private void loginButton_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void loginButton_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void loginButton_Click(object sender, EventArgs e)
        {

            string phoneNum = usernameField.Text;
            string password = passwordField.Text;

            if (usernameField.Text == "" || passwordField.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (phoneNum == null || phoneNum == null)
            {
                MessageBox.Show("Phone Number Required.");
                return;
            }

            if (password == null || password == null)
            {
                MessageBox.Show("Password Required.");
                return;
            }

            UserManager userManager = new UserManager();
            Users user = new UserManager().LoginUser(phoneNum, password);
            if (user != null)
            {
                MessageBox.Show($"Welccome back, {user.FirstName}!");
                ProfileRequested?.Invoke(this, user);
                return;

            }

            MessageBox.Show("Phone number or Password is incorrect.");
           
        }
        private void LoginControl_Load(object sender, EventArgs e)
        {

        }

        private void registerLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistrationRequested?.Invoke(this, EventArgs.Empty);
        }


    }
}
