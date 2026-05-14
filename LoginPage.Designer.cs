namespace Super_Market_Management
{
    partial class Login_Page
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LoginLeftPanel = new Panel();
            loginleftpanelpicture = new PictureBox();
            LoginPageSignupButton = new Button();
            LoginLeftPanelLabel = new Label();
            LoginRightPanel = new Panel();
            logincompanynamelabel = new Label();
            loginpageloginbutton = new Button();
            loginpasswordcheckbox = new CheckBox();
            loginpasswordtextbox = new TextBox();
            LoginPasswordLabel = new Label();
            LoginUsernametextbox = new TextBox();
            LoginUserNameLabel = new Label();
            LoginLeftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)loginleftpanelpicture).BeginInit();
            LoginRightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // LoginLeftPanel
            // 
            LoginLeftPanel.BackColor = Color.Ivory;
            LoginLeftPanel.Controls.Add(loginleftpanelpicture);
            LoginLeftPanel.Controls.Add(LoginPageSignupButton);
            LoginLeftPanel.Controls.Add(LoginLeftPanelLabel);
            LoginLeftPanel.Location = new Point(12, 12);
            LoginLeftPanel.Name = "LoginLeftPanel";
            LoginLeftPanel.Size = new Size(487, 653);
            LoginLeftPanel.TabIndex = 0;
            // 
            // loginleftpanelpicture
            // 
            loginleftpanelpicture.Location = new Point(16, 18);
            loginleftpanelpicture.Name = "loginleftpanelpicture";
            loginleftpanelpicture.Size = new Size(455, 480);
            loginleftpanelpicture.TabIndex = 3;
            loginleftpanelpicture.TabStop = false;
            // 
            // LoginPageSignupButton
            // 
            LoginPageSignupButton.BackColor = Color.Khaki;
            LoginPageSignupButton.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            LoginPageSignupButton.Location = new Point(117, 576);
            LoginPageSignupButton.Name = "LoginPageSignupButton";
            LoginPageSignupButton.Size = new Size(217, 46);
            LoginPageSignupButton.TabIndex = 1;
            LoginPageSignupButton.Text = "Sign Up";
            LoginPageSignupButton.UseVisualStyleBackColor = false;
            LoginPageSignupButton.Click += LoginPageSignupButton_Click;
            // 
            // LoginLeftPanelLabel
            // 
            LoginLeftPanelLabel.BackColor = Color.Khaki;
            LoginLeftPanelLabel.BorderStyle = BorderStyle.Fixed3D;
            LoginLeftPanelLabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            LoginLeftPanelLabel.Location = new Point(58, 525);
            LoginLeftPanelLabel.Name = "LoginLeftPanelLabel";
            LoginLeftPanelLabel.Size = new Size(367, 39);
            LoginLeftPanelLabel.TabIndex = 0;
            LoginLeftPanelLabel.Text = "Have No Account?";
            LoginLeftPanelLabel.TextAlign = ContentAlignment.TopCenter;
            LoginLeftPanelLabel.Click += LoginLeftPanelLabel_Click;
            // 
            // LoginRightPanel
            // 
            LoginRightPanel.BackColor = Color.Ivory;
            LoginRightPanel.Controls.Add(logincompanynamelabel);
            LoginRightPanel.Controls.Add(loginpageloginbutton);
            LoginRightPanel.Controls.Add(loginpasswordcheckbox);
            LoginRightPanel.Controls.Add(loginpasswordtextbox);
            LoginRightPanel.Controls.Add(LoginPasswordLabel);
            LoginRightPanel.Controls.Add(LoginUsernametextbox);
            LoginRightPanel.Controls.Add(LoginUserNameLabel);
            LoginRightPanel.Location = new Point(518, 12);
            LoginRightPanel.Name = "LoginRightPanel";
            LoginRightPanel.Size = new Size(757, 653);
            LoginRightPanel.TabIndex = 1;
            // 
            // logincompanynamelabel
            // 
            logincompanynamelabel.AutoSize = true;
            logincompanynamelabel.BackColor = Color.Beige;
            logincompanynamelabel.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logincompanynamelabel.Location = new Point(215, 112);
            logincompanynamelabel.Name = "logincompanynamelabel";
            logincompanynamelabel.Size = new Size(253, 36);
            logincompanynamelabel.TabIndex = 7;
            logincompanynamelabel.Text = "Mayer Dowa Market";
            // 
            // loginpageloginbutton
            // 
            loginpageloginbutton.BackColor = Color.Khaki;
            loginpageloginbutton.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            loginpageloginbutton.Location = new Point(320, 346);
            loginpageloginbutton.Name = "loginpageloginbutton";
            loginpageloginbutton.Size = new Size(111, 41);
            loginpageloginbutton.TabIndex = 6;
            loginpageloginbutton.Text = "Login";
            loginpageloginbutton.UseVisualStyleBackColor = false;
            loginpageloginbutton.Click += loginpageloginbutton_Click;
            // 
            // loginpasswordcheckbox
            // 
            loginpasswordcheckbox.AutoSize = true;
            loginpasswordcheckbox.Location = new Point(239, 321);
            loginpasswordcheckbox.Name = "loginpasswordcheckbox";
            loginpasswordcheckbox.Size = new Size(108, 19);
            loginpasswordcheckbox.TabIndex = 5;
            loginpasswordcheckbox.Text = "Show Password";
            loginpasswordcheckbox.UseVisualStyleBackColor = true;
            // 
            // loginpasswordtextbox
            // 
            loginpasswordtextbox.Location = new Point(239, 292);
            loginpasswordtextbox.Name = "loginpasswordtextbox";
            loginpasswordtextbox.PasswordChar = '*';
            loginpasswordtextbox.Size = new Size(270, 23);
            loginpasswordtextbox.TabIndex = 4;
            // 
            // LoginPasswordLabel
            // 
            LoginPasswordLabel.AutoSize = true;
            LoginPasswordLabel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginPasswordLabel.Location = new Point(239, 269);
            LoginPasswordLabel.Name = "LoginPasswordLabel";
            LoginPasswordLabel.Size = new Size(81, 20);
            LoginPasswordLabel.TabIndex = 3;
            LoginPasswordLabel.Text = "Password :";
            LoginPasswordLabel.Click += label3_Click;
            // 
            // LoginUsernametextbox
            // 
            LoginUsernametextbox.Location = new Point(239, 230);
            LoginUsernametextbox.Name = "LoginUsernametextbox";
            LoginUsernametextbox.Size = new Size(270, 23);
            LoginUsernametextbox.TabIndex = 1;
            // 
            // LoginUserNameLabel
            // 
            LoginUserNameLabel.AutoSize = true;
            LoginUserNameLabel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginUserNameLabel.Location = new Point(239, 207);
            LoginUserNameLabel.Name = "LoginUserNameLabel";
            LoginUserNameLabel.Size = new Size(93, 20);
            LoginUserNameLabel.TabIndex = 0;
            LoginUserNameLabel.Text = "User Name :";
            // 
            // Login_Page
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleGoldenrod;
            ClientSize = new Size(1287, 677);
            Controls.Add(LoginRightPanel);
            Controls.Add(LoginLeftPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "Login_Page";
            Text = "Login Page";
            Load += LoginPage_Load;
            LoginLeftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)loginleftpanelpicture).EndInit();
            LoginRightPanel.ResumeLayout(false);
            LoginRightPanel.PerformLayout();
            ResumeLayout(false);
        }



        #endregion

        private Panel LoginLeftPanel;
        private Panel LoginRightPanel;
        private Label LoginLeftPanelLabel;
        private Button LoginPageSignupButton;
        private Label LoginUserNameLabel;
        private TextBox LoginUsernametextbox;
        private Label LoginPasswordLabel;
        private CheckBox loginpasswordcheckbox;
        private TextBox loginpasswordtextbox;
        private Button loginpageloginbutton;
        private PictureBox loginleftpanelpicture;
        private Label logincompanynamelabel;
    }
}
