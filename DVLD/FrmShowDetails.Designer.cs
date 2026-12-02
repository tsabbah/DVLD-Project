namespace UserControls
{
    partial class FrmShowDetails
    {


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
            this.personalDetails1 = new UserControls.PersonalDetails();
            this.buttonClose = new System.Windows.Forms.Button();
            this.SuspendLayout();


            this.personalDetails1.Location = new System.Drawing.Point(12, 12);
            this.personalDetails1.Name = "personalDetails1";
            this.personalDetails1.PersonalID = -1;
            this.personalDetails1.Size = new System.Drawing.Size(1025, 614);
            this.personalDetails1.TabIndex = 0;
            this.personalDetails1.UserID = -1;


            this.buttonClose.BackColor = System.Drawing.Color.White;
            this.buttonClose.Location = new System.Drawing.Point(907, 645);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(100, 45);
            this.buttonClose.TabIndex = 40;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = false;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);


            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 714);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.personalDetails1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmShowDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmShowDetails";
            this.Load += new System.EventHandler(this.FrmShowDetails_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private PersonalDetails personalDetails1;
        private System.Windows.Forms.Button buttonClose;
    }
}
