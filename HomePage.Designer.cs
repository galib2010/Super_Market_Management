namespace Super_Market_Management
{
    partial class HomePage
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            homepageleftflowlayoutpanel = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            button1 = new Button();
            homepageleftflowlayoutpanel.SuspendLayout();
            SuspendLayout();
            // 
            // homepageleftflowlayoutpanel
            // 
            homepageleftflowlayoutpanel.BackColor = Color.LemonChiffon;
            homepageleftflowlayoutpanel.Controls.Add(button1);
            homepageleftflowlayoutpanel.Location = new Point(12, 97);
            homepageleftflowlayoutpanel.Name = "homepageleftflowlayoutpanel";
            homepageleftflowlayoutpanel.Size = new Size(268, 568);
            homepageleftflowlayoutpanel.TabIndex = 0;
            homepageleftflowlayoutpanel.Paint += homepageleftflowlayoutpanel_Paint;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = Color.LemonChiffon;
            flowLayoutPanel2.Location = new Point(286, 97);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(989, 568);
            flowLayoutPanel2.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(251, 34);
            button1.TabIndex = 0;
            button1.Text = "Home";
            button1.UseVisualStyleBackColor = true;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleGoldenrod;
            ClientSize = new Size(1287, 677);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(homepageleftflowlayoutpanel);
            Name = "HomePage";
            Text = "HomePage";
            homepageleftflowlayoutpanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel homepageleftflowlayoutpanel;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button button1;
    }
}