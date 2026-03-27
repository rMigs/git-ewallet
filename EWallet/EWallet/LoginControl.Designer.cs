namespace EWallet
{
    partial class LoginControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginControl));
            registerLink = new LinkLabel();
            loginButton = new Button();
            usernameField = new TextBox();
            passwordField = new TextBox();
            SuspendLayout();
            // 
            // registerLink
            // 
            registerLink.AutoSize = true;
            registerLink.Location = new Point(85, 480);
            registerLink.Name = "registerLink";
            registerLink.Size = new Size(227, 64);
            registerLink.TabIndex = 2;
            registerLink.TabStop = true;
            registerLink.Text = "   \r\n       Register Here   ";
            registerLink.LinkClicked += registerLink_LinkClicked;
            // 
            // loginButton
            // 
            loginButton.Location = new Point(362, 480);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(202, 70);
            loginButton.TabIndex = 3;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = true;
            // 
            // usernameField
            // 
            usernameField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            usernameField.BackColor = Color.Gainsboro;
            usernameField.BorderStyle = BorderStyle.FixedSingle;
            usernameField.Location = new Point(130, 272);
            usernameField.Name = "usernameField";
            usernameField.Size = new Size(387, 39);
            usernameField.TabIndex = 4;
            // 
            // passwordField
            // 
            passwordField.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            passwordField.BackColor = Color.Gainsboro;
            passwordField.BorderStyle = BorderStyle.FixedSingle;
            passwordField.Location = new Point(130, 373);
            passwordField.Name = "passwordField";
            passwordField.PasswordChar = '*';
            passwordField.Size = new Size(387, 39);
            passwordField.TabIndex = 5;
            // 
            // LoginControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            Controls.Add(passwordField);
            Controls.Add(usernameField);
            Controls.Add(loginButton);
            Controls.Add(registerLink);
            Name = "LoginControl";
            Size = new Size(660, 800);
            Load += LoginControl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private LinkLabel registerLink;
        private Button loginButton;
        private TextBox usernameField;
        private TextBox passwordField;
    }
}
