namespace EWallet
{
    partial class ProfileControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProfileControl));
            Changes = new LinkLabel();
            Logout = new LinkLabel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // Changes
            // 
            Changes.AutoSize = true;
            Changes.Location = new Point(275, 576);
            Changes.Name = "Changes";
            Changes.Size = new Size(121, 32);
            Changes.TabIndex = 0;
            Changes.TabStop = true;
            Changes.Text = "linkLabel1";
            Changes.LinkClicked += Changes_LinkClicked;
            // 
            // Logout
            // 
            Logout.AutoSize = true;
            Logout.Location = new Point(287, 619);
            Logout.Name = "Logout";
            Logout.Size = new Size(89, 32);
            Logout.TabIndex = 1;
            Logout.TabStop = true;
            Logout.Text = "Logout";
            Logout.LinkClicked += Logout_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(181, 257);
            label1.Name = "label1";
            label1.Size = new Size(78, 32);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(181, 353);
            label2.Name = "label2";
            label2.Size = new Size(78, 32);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(181, 446);
            label3.Name = "label3";
            label3.Size = new Size(78, 32);
            label3.TabIndex = 4;
            label3.Text = "label3";
            // 
            // ProfileControl
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Logout);
            Controls.Add(Changes);
            Name = "ProfileControl";
            Size = new Size(623, 831);
            Load += ProfileControl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel Changes;
        private LinkLabel Logout;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
