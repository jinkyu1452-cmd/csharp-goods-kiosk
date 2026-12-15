namespace first_project_g
{
    partial class Form_FittingRoom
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
            pbFitting = new PictureBox();
            cbHat = new ComboBox();
            cbTop = new ComboBox();
            cbBottom = new ComboBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbFitting).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // pbFitting
            // 
            pbFitting.BackColor = Color.Black;
            pbFitting.Location = new Point(12, 12);
            pbFitting.Name = "pbFitting";
            pbFitting.Size = new Size(429, 426);
            pbFitting.SizeMode = PictureBoxSizeMode.Zoom;
            pbFitting.TabIndex = 0;
            pbFitting.TabStop = false;
            // 
            // cbHat
            // 
            cbHat.DropDownStyle = ComboBoxStyle.DropDownList;
            cbHat.FormattingEnabled = true;
            cbHat.Items.AddRange(new object[] { "없모", "빨모", "검모", "노모" });
            cbHat.Location = new Point(37, 37);
            cbHat.Name = "cbHat";
            cbHat.Size = new Size(121, 23);
            cbHat.TabIndex = 1;
            // 
            // cbTop
            // 
            cbTop.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTop.FormattingEnabled = true;
            cbTop.Items.AddRange(new object[] { "없상", "흰상", "네상", "청상" });
            cbTop.Location = new Point(37, 37);
            cbTop.Name = "cbTop";
            cbTop.Size = new Size(121, 23);
            cbTop.TabIndex = 1;
            // 
            // cbBottom
            // 
            cbBottom.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBottom.FormattingEnabled = true;
            cbBottom.Items.AddRange(new object[] { "없하", "청하", "검하", "황하" });
            cbBottom.Location = new Point(37, 37);
            cbBottom.Name = "cbBottom";
            cbBottom.Size = new Size(121, 23);
            cbBottom.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbHat);
            groupBox1.Location = new Point(479, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(193, 92);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "모자";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cbTop);
            groupBox2.Location = new Point(479, 146);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(193, 92);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "상의";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(cbBottom);
            groupBox3.Location = new Point(479, 261);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(193, 92);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "하의";
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.ActiveCaptionText;
            btnClose.Font = new Font("한컴 말랑말랑 Bold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnClose.ForeColor = SystemColors.ButtonFace;
            btnClose.Location = new Point(479, 373);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(193, 51);
            btnClose.TabIndex = 3;
            btnClose.Text = "피팅 종료 및 닫기";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // Form_FittingRoom
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(707, 450);
            Controls.Add(btnClose);
            Controls.Add(pbFitting);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form_FittingRoom";
            Text = "Form_FittingRoom";
            Load += Form_FittingRoom_Load;
            ((System.ComponentModel.ISupportInitialize)pbFitting).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbFitting;
        private ComboBox cbHat;
        private ComboBox cbTop;
        private ComboBox cbBottom;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button btnClose;
    }
}