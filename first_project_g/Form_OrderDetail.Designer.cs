namespace first_project_g
{
    partial class Form_OrderDetail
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
            lblName = new Label();
            lblPhone = new Label();
            lblAddress = new Label();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = SystemColors.ActiveCaptionText;
            lblName.Font = new Font("한컴 고딕", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            lblName.ForeColor = SystemColors.ButtonHighlight;
            lblName.Location = new Point(54, 55);
            lblName.Name = "lblName";
            lblName.Size = new Size(66, 25);
            lblName.TabIndex = 0;
            lblName.Text = "label1";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.BackColor = SystemColors.ActiveCaptionText;
            lblPhone.Font = new Font("한컴 고딕", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            lblPhone.ForeColor = SystemColors.ButtonHighlight;
            lblPhone.Location = new Point(54, 118);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(66, 25);
            lblPhone.TabIndex = 0;
            lblPhone.Text = "label1";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = SystemColors.ActiveCaptionText;
            lblAddress.Font = new Font("한컴 고딕", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            lblAddress.ForeColor = SystemColors.ButtonHighlight;
            lblAddress.Location = new Point(54, 176);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(66, 25);
            lblAddress.TabIndex = 0;
            lblAddress.Text = "label1";
            // 
            // btnClose
            // 
            btnClose.Font = new Font("한컴 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnClose.Location = new Point(375, 231);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 31);
            btnClose.TabIndex = 1;
            btnClose.Text = "세부정보 닫기";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // Form_OrderDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(517, 274);
            Controls.Add(btnClose);
            Controls.Add(lblAddress);
            Controls.Add(lblPhone);
            Controls.Add(lblName);
            Name = "Form_OrderDetail";
            Text = "Form_OrderDetail";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblName;
        private Label lblPhone;
        private Label lblAddress;
        private Button btnClose;
    }
}