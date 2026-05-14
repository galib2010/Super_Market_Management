namespace Super_Market_Management
{
    partial class Registration
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            LoginLeftPanel = new Panel();
            Registrationleftpanelpicture = new PictureBox();
            RegistrationSigninButton = new Button();
            RegistrationLeftPanelLabel = new Label();
            LoginRightPanel = new Panel();
            registrationconfirmpasswordcheckbox = new CheckBox();
            registrationconfirmpasswordtextbox = new TextBox();
            registrationconfirmpasswordlabel = new Label();
            registrationemailtextbox = new TextBox();
            registrationemaillabel = new Label();
            Registrationregisterbutton = new Button();
            Registrationpasswordcheckbox = new CheckBox();
            Registrationpasswordtextbox = new TextBox();
            RegistrationPasswordLabel = new Label();
            RegistrationUsernametextbox = new TextBox();
            RegistrationUserNameLabel = new Label();
            LoginLeftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Registrationleftpanelpicture).BeginInit();
            LoginRightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // LoginLeftPanel
            // 
            LoginLeftPanel.BackColor = Color.Ivory;
            LoginLeftPanel.Controls.Add(Registrationleftpanelpicture);
            LoginLeftPanel.Controls.Add(RegistrationSigninButton);
            LoginLeftPanel.Controls.Add(RegistrationLeftPanelLabel);
            LoginLeftPanel.Location = new Point(12, 12);
            LoginLeftPanel.Name = "LoginLeftPanel";
            LoginLeftPanel.Size = new Size(487, 653);
            LoginLeftPanel.TabIndex = 0;
            // 
            // Registrationleftpanelpicture
            // 
            Registrationleftpanelpicture.Location = new Point(16, 18);
            Registrationleftpanelpicture.Name = "Registrationleftpanelpicture";
            Registrationleftpanelpicture.Size = new Size(455, 480);
            Registrationleftpanelpicture.TabIndex = 0;
            Registrationleftpanelpicture.TabStop = false;
            Registrationleftpanelpicture.Click += Registrationleftpanelpicture_Click;
            // 
            // RegistrationSigninButton
            // 
            RegistrationSigninButton.BackColor = Color.Khaki;
            RegistrationSigninButton.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            RegistrationSigninButton.Location = new Point(117, 576);
            RegistrationSigninButton.Name = "RegistrationSigninButton";
            RegistrationSigninButton.Size = new Size(217, 46);
            RegistrationSigninButton.TabIndex = 1;
            RegistrationSigninButton.Text = "Sign In";
            RegistrationSigninButton.UseVisualStyleBackColor = false;
            RegistrationSigninButton.Click += LoginPageSignupButton_Click;
            // 
            // RegistrationLeftPanelLabel
            // 
            RegistrationLeftPanelLabel.BackColor = Color.Khaki;
            RegistrationLeftPanelLabel.BorderStyle = BorderStyle.Fixed3D;
            RegistrationLeftPanelLabel.Font = new Font("Segoe UI", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            RegistrationLeftPanelLabel.Location = new Point(58, 525);
            RegistrationLeftPanelLabel.Name = "RegistrationLeftPanelLabel";
            RegistrationLeftPanelLabel.Size = new Size(367, 39);
            RegistrationLeftPanelLabel.TabIndex = 2;
            RegistrationLeftPanelLabel.Text = "Have an Account?";
            RegistrationLeftPanelLabel.TextAlign = ContentAlignment.TopCenter;
            RegistrationLeftPanelLabel.Click += LoginLeftPanelLabel_Click;
            // 
            // LoginRightPanel
            // 
            LoginRightPanel.BackColor = Color.Ivory;
            LoginRightPanel.Controls.Add(registrationconfirmpasswordcheckbox);
            LoginRightPanel.Controls.Add(registrationconfirmpasswordtextbox);
            LoginRightPanel.Controls.Add(registrationconfirmpasswordlabel);
            LoginRightPanel.Controls.Add(registrationemailtextbox);
            LoginRightPanel.Controls.Add(registrationemaillabel);
            LoginRightPanel.Controls.Add(Registrationregisterbutton);
            LoginRightPanel.Controls.Add(Registrationpasswordcheckbox);
            LoginRightPanel.Controls.Add(Registrationpasswordtextbox);
            LoginRightPanel.Controls.Add(RegistrationPasswordLabel);
            LoginRightPanel.Controls.Add(RegistrationUsernametextbox);
            LoginRightPanel.Controls.Add(RegistrationUserNameLabel);
            LoginRightPanel.Location = new Point(518, 12);
            LoginRightPanel.Name = "LoginRightPanel";
            LoginRightPanel.Size = new Size(757, 653);
            LoginRightPanel.TabIndex = 0;
            // 
            // registrationconfirmpasswordcheckbox
            // 
            registrationconfirmpasswordcheckbox.AutoSize = true;
            registrationconfirmpasswordcheckbox.Location = new Point(204, 402);
            registrationconfirmpasswordcheckbox.Name = "registrationconfirmpasswordcheckbox";
            registrationconfirmpasswordcheckbox.Size = new Size(108, 19);
            registrationconfirmpasswordcheckbox.TabIndex = 8;
            registrationconfirmpasswordcheckbox.Text = "Show Password";
            // 
            // registrationconfirmpasswordtextbox
            // 
            registrationconfirmpasswordtextbox.Location = new Point(204, 373);
            registrationconfirmpasswordtextbox.Name = "registrationconfirmpasswordtextbox";
            registrationconfirmpasswordtextbox.PasswordChar = '*';
            registrationconfirmpasswordtextbox.Size = new Size(270, 23);
            registrationconfirmpasswordtextbox.TabIndex = 9;
            // 
            // registrationconfirmpasswordlabel
            // 
            registrationconfirmpasswordlabel.AutoSize = true;
            registrationconfirmpasswordlabel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            registrationconfirmpasswordlabel.Location = new Point(204, 350);
            registrationconfirmpasswordlabel.Name = "registrationconfirmpasswordlabel";
            registrationconfirmpasswordlabel.Size = new Size(140, 20);
            registrationconfirmpasswordlabel.TabIndex = 10;
            registrationconfirmpasswordlabel.Text = "Confirm Password :";
            // 
            // registrationemailtextbox
            // 
            registrationemailtextbox.Location = new Point(204, 165);
            registrationemailtextbox.Name = "registrationemailtextbox";
            registrationemailtextbox.Size = new Size(270, 23);
            registrationemailtextbox.TabIndex = 7;
            registrationemailtextbox.TextChanged += registrationemailtextbox_TextChanged;
            // 
            // registrationemaillabel
            // 
            registrationemaillabel.AutoSize = true;
            registrationemaillabel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            registrationemaillabel.Location = new Point(204, 142);
            registrationemaillabel.Name = "registrationemaillabel";
            registrationemaillabel.Size = new Size(54, 20);
            registrationemaillabel.TabIndex = 6;
            registrationemaillabel.Text = "Email :";
            // 
            // Registrationregisterbutton
            // 
            Registrationregisterbutton.BackColor = Color.Khaki;
            Registrationregisterbutton.Font = new Font("Segoe UI", 14.25F, FontStyle.Italic);
            Registrationregisterbutton.Location = new Point(280, 443);
            Registrationregisterbutton.Name = "Registrationregisterbutton";
            Registrationregisterbutton.Size = new Size(111, 41);
            Registrationregisterbutton.TabIndex = 0;
            Registrationregisterbutton.Text = "Register";
            Registrationregisterbutton.UseVisualStyleBackColor = false;
            Registrationregisterbutton.Click += loginpageloginbutton_Click;
            // 
            // Registrationpasswordcheckbox
            // 
            Registrationpasswordcheckbox.AutoSize = true;
            Registrationpasswordcheckbox.Location = new Point(204, 321);
            Registrationpasswordcheckbox.Name = "Registrationpasswordcheckbox";
            Registrationpasswordcheckbox.Size = new Size(108, 19);
            Registrationpasswordcheckbox.TabIndex = 1;
            Registrationpasswordcheckbox.Text = "Show Password";
            // 
            // Registrationpasswordtextbox
            // 
            Registrationpasswordtextbox.Location = new Point(204, 292);
            Registrationpasswordtextbox.Name = "Registrationpasswordtextbox";
            Registrationpasswordtextbox.PasswordChar = '*';
            Registrationpasswordtextbox.Size = new Size(270, 23);
            Registrationpasswordtextbox.TabIndex = 2;
            Registrationpasswordtextbox.TextChanged += Registrationpasswordtextbox_TextChanged;
            // 
            // RegistrationPasswordLabel
            // 
            RegistrationPasswordLabel.AutoSize = true;
            RegistrationPasswordLabel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            RegistrationPasswordLabel.Location = new Point(204, 269);
            RegistrationPasswordLabel.Name = "RegistrationPasswordLabel";
            RegistrationPasswordLabel.Size = new Size(81, 20);
            RegistrationPasswordLabel.TabIndex = 3;
            RegistrationPasswordLabel.Text = "Password :";
            RegistrationPasswordLabel.Click += label3_Click;
            // 
            // RegistrationUsernametextbox
            // 
            RegistrationUsernametextbox.Location = new Point(204, 232);
            RegistrationUsernametextbox.Name = "RegistrationUsernametextbox";
            RegistrationUsernametextbox.Size = new Size(270, 23);
            RegistrationUsernametextbox.TabIndex = 4;
            // 
            // RegistrationUserNameLabel
            // 
            RegistrationUserNameLabel.AutoSize = true;
            RegistrationUserNameLabel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            RegistrationUserNameLabel.Location = new Point(204, 209);
            RegistrationUserNameLabel.Name = "RegistrationUserNameLabel";
            RegistrationUserNameLabel.Size = new Size(93, 20);
            RegistrationUserNameLabel.TabIndex = 5;
            RegistrationUserNameLabel.Text = "User Name :";
            // 
            // Registration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleGoldenrod;
            ClientSize = new Size(1287, 677);
            Controls.Add(LoginRightPanel);
            Controls.Add(LoginLeftPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Registration";
            Text = "Registration Page";
            LoginLeftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Registrationleftpanelpicture).EndInit();
            LoginRightPanel.ResumeLayout(false);
            LoginRightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel LoginLeftPanel;
        private Panel LoginRightPanel;
        private Label RegistrationLeftPanelLabel;
        private Button RegistrationSigninButton;
        private Label RegistrationUserNameLabel;
        private TextBox RegistrationUsernametextbox;
        private Label RegistrationPasswordLabel;
        private CheckBox Registrationpasswordcheckbox;
        private TextBox Registrationpasswordtextbox;
        private Button Registrationregisterbutton;
        private PictureBox Registrationleftpanelpicture;
        private Label registrationemaillabel;
        private CheckBox registrationconfirmpasswordcheckbox;
        private TextBox registrationconfirmpasswordtextbox;
        private Label registrationconfirmpasswordlabel;
        private TextBox registrationemailtextbox;
    }
}