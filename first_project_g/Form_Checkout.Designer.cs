namespace first_project_g
{
    partial class Form_Checkout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Checkout));
            btnPayCard = new Button();
            btnPayKaKao = new Button();
            btnPayNaver = new Button();
            btnPayToss = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnPayCard
            // 
            btnPayCard.BackColor = SystemColors.ButtonHighlight;
            btnPayCard.BackgroundImage = (Image)resources.GetObject("btnPayCard.BackgroundImage");
            btnPayCard.BackgroundImageLayout = ImageLayout.Zoom;
            btnPayCard.Font = new Font("한컴 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnPayCard.ForeColor = SystemColors.ButtonHighlight;
            btnPayCard.Location = new Point(28, 75);
            btnPayCard.Name = "btnPayCard";
            btnPayCard.Size = new Size(142, 99);
            btnPayCard.TabIndex = 1;
            btnPayCard.UseVisualStyleBackColor = false;
            btnPayCard.Click += btnPayCard_Click;
            // 
            // btnPayKaKao
            // 
            btnPayKaKao.BackgroundImage = (Image)resources.GetObject("btnPayKaKao.BackgroundImage");
            btnPayKaKao.BackgroundImageLayout = ImageLayout.Stretch;
            btnPayKaKao.Location = new Point(201, 75);
            btnPayKaKao.Name = "btnPayKaKao";
            btnPayKaKao.Size = new Size(142, 99);
            btnPayKaKao.TabIndex = 1;
            btnPayKaKao.UseVisualStyleBackColor = true;
            btnPayKaKao.Click += btnPayKakao_Click;
            // 
            // btnPayNaver
            // 
            btnPayNaver.BackgroundImage = (Image)resources.GetObject("btnPayNaver.BackgroundImage");
            btnPayNaver.BackgroundImageLayout = ImageLayout.Stretch;
            btnPayNaver.Location = new Point(28, 201);
            btnPayNaver.Name = "btnPayNaver";
            btnPayNaver.Size = new Size(142, 99);
            btnPayNaver.TabIndex = 1;
            btnPayNaver.UseVisualStyleBackColor = true;
            btnPayNaver.Click += btnPayNaver_Click;
            // 
            // btnPayToss
            // 
            btnPayToss.BackgroundImage = (Image)resources.GetObject("btnPayToss.BackgroundImage");
            btnPayToss.BackgroundImageLayout = ImageLayout.Stretch;
            btnPayToss.Location = new Point(201, 201);
            btnPayToss.Name = "btnPayToss";
            btnPayToss.Size = new Size(142, 99);
            btnPayToss.TabIndex = 1;
            btnPayToss.UseVisualStyleBackColor = true;
            btnPayToss.Click += btnPayToss_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("한컴 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(113, 24);
            label1.Name = "label1";
            label1.Size = new Size(138, 27);
            label1.TabIndex = 2;
            label1.Text = "결제수단 선택";
            // 
            // Form_Checkout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(373, 329);
            Controls.Add(label1);
            Controls.Add(btnPayToss);
            Controls.Add(btnPayKaKao);
            Controls.Add(btnPayNaver);
            Controls.Add(btnPayCard);
            Name = "Form_Checkout";
            Text = "Form_Checkout";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnPayCard;
        private Button btnPayKaKao;
        private Button btnPayNaver;
        private Button btnPayToss;
        private Label label1;
    }
}