using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EWallet
{
    public partial class RegistrationControl : UserControl
    {
        public event EventHandler LoginRequested;
        public RegistrationControl()
        {
            InitializeComponent();

            submitButton.Text = "";
            submitButton.BackColor = Color.Transparent;
            submitButton.FlatStyle = FlatStyle.Flat;
            submitButton.FlatAppearance.BorderSize = 0;
            submitButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            submitButton.FlatAppearance.MouseOverBackColor = Color.Transparent;

            submitButton.MouseEnter += submitButton_MouseEnter;
            submitButton.MouseLeave += submitButton_MouseLeave;
            submitButton.Click += submitButton_Click;

            backToLogin.BackColor = Color.Transparent;
            backToLogin.LinkColor = Color.Transparent;
            backToLogin.ActiveLinkColor = Color.Transparent;
            backToLogin.VisitedLinkColor = Color.Transparent;
            backToLogin.LinkBehavior = LinkBehavior.NeverUnderline;
            backToLogin.TabStop = false;
        }

        private void submitButton_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void submitButton_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            string firstName = firstNameReg.Text;
            string lastName = lastNameReg.Text;
            string phoneNum = phoneNumReg.Text;
            string password = passwordReg.Text;

            if (firstNameReg.Text == "" || lastNameReg.Text == "" || phoneNumReg.Text == "" || passwordReg.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (phoneNumReg.Text.Length != 11 || !long.TryParse(phoneNumReg.Text, out _))
            {
                MessageBox.Show("Please enter a valid 11-digit phone number.");
                return;
            }
            if (passwordReg.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.");
                return;
            }

            Users newUser = new Users(firstName, lastName, phoneNum, password);
            UserManager userManager = new UserManager();

            if (userManager.AddUser(newUser))
            {
                MessageBox.Show("Registration successful! You can now log in.");
                LoginRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("A user with this phone number already exists. Please use a different phone number.");
            }

        }

        private void RegistrationControl_Load(object sender, EventArgs e)
        {

        }

        private void backToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
