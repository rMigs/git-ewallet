namespace EWallet
{
    partial class RegistrationControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationControl));
            submitButton = new Button();
            backToLogin = new LinkLabel();
            firstNameReg = new TextBox();
            lastNameReg = new TextBox();
            phoneNumReg = new TextBox();
            passwordReg = new TextBox();
            SuspendLayout();
            // 
            // submitButton
            // 
            submitButton.Location = new Point(213, 578);
            submitButton.Name = "submitButton";
            submitButton.Size = new Size(189, 46);
            submitButton.TabIndex = 1;
            submitButton.Text = "Sign Up";
            submitButton.UseVisualStyleBackColor = true;
            // 
            // backToLogin
            // 
            backToLogin.AutoSize = true;
            backToLogin.Location = new Point(232, 634);
            backToLogin.Name = "backToLogin";
            backToLogin.Size = new Size(158, 32);
            backToLogin.TabIndex = 2;
            backToLogin.TabStop = true;
            backToLogin.Text = "Back to Login";
            backToLogin.LinkClicked += backToLogin_LinkClicked;
            // 
            // firstNameReg
            // 
            firstNameReg.BackColor = SystemColors.ScrollBar;
            firstNameReg.Location = new Point(111, 254);
            firstNameReg.Name = "firstNameReg";
            firstNameReg.Size = new Size(410, 39);
            firstNameReg.TabIndex = 7;
            // 
            // lastNameReg
            // 
            lastNameReg.BackColor = SystemColors.ScrollBar;
            lastNameReg.Location = new Point(111, 347);
            lastNameReg.Name = "lastNameReg";
            lastNameReg.Size = new Size(410, 39);
            lastNameReg.TabIndex = 8;
            // 
            // phoneNumReg
            // 
            phoneNumReg.BackColor = SystemColors.ScrollBar;
            phoneNumReg.Location = new Point(111, 435);
            phoneNumReg.Name = "phoneNumReg";
            phoneNumReg.Size = new Size(410, 39);
            phoneNumReg.TabIndex = 9;
            // 
            // passwordReg
            // 
            passwordReg.BackColor = SystemColors.ScrollBar;
            passwordReg.Location = new Point(111, 521);
            passwordReg.Multiline = true;
            passwordReg.Name = "passwordReg";
            passwordReg.PasswordChar = '*';
            passwordReg.Size = new Size(410, 39);
            passwordReg.TabIndex = 10;
            // 
            // RegistrationControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            Controls.Add(passwordReg);
            Controls.Add(phoneNumReg);
            Controls.Add(lastNameReg);
            Controls.Add(firstNameReg);
            Controls.Add(backToLogin);
            Controls.Add(submitButton);
            Name = "RegistrationControl";
            Size = new Size(660, 800);
            Load += RegistrationControl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button submitButton;
        private LinkLabel backToLogin;
        private Label firstName;
        private Label lastName;
        private Label registerPhoneNo;
        private Label passwordRegister;
        private TextBox firstNameReg;
        private TextBox lastNameReg;
        private TextBox phoneNumReg;
        private TextBox passwordReg;
    }
}
