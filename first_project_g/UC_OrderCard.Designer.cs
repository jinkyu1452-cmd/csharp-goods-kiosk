namespace first_project_g
{
    partial class UC_OrderCard
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_OrderCard));
            lblItemName = new Label();
            lblDate = new Label();
            lblStatus = new Label();
            lblPriceQty = new Label();
            lblShowDetails = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Font = new Font("한컴 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblItemName.Location = new Point(148, 27);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(44, 17);
            lblItemName.TabIndex = 1;
            lblItemName.Text = "상품명";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("한컴 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblDate.Location = new Point(649, 27);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(56, 17);
            lblDate.TabIndex = 1;
            lblDate.Text = "배송상태";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("한컴 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatus.Location = new Point(649, 68);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(56, 17);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "주문일자";
            // 
            // lblPriceQty
            // 
            lblPriceQty.AutoSize = true;
            lblPriceQty.Font = new Font("한컴 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblPriceQty.Location = new Point(148, 68);
            lblPriceQty.Name = "lblPriceQty";
            lblPriceQty.Size = new Size(59, 17);
            lblPriceQty.TabIndex = 1;
            lblPriceQty.Text = "수량 금액";
            // 
            // lblShowDetails
            // 
            lblShowDetails.AutoSize = true;
            lblShowDetails.Font = new Font("맑은 고딕", 9F, FontStyle.Underline, GraphicsUnit.Point);
            lblShowDetails.ForeColor = SystemColors.ActiveCaption;
            lblShowDetails.Location = new Point(694, 104);
            lblShowDetails.Name = "lblShowDetails";
            lblShowDetails.Size = new Size(99, 15);
            lblShowDetails.TabIndex = 2;
            lblShowDetails.Text = "🔍 세부정보 표시";
            lblShowDetails.Click += lblShowDetails_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(110, 106);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // UC_OrderCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            Controls.Add(pictureBox1);
            Controls.Add(lblShowDetails);
            Controls.Add(lblPriceQty);
            Controls.Add(lblStatus);
            Controls.Add(lblDate);
            Controls.Add(lblItemName);
            Name = "UC_OrderCard";
            Size = new Size(817, 130);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblItemName;
        private Label lblDate;
        private Label lblStatus;
        private Label lblPriceQty;
        private Label lblShowDetails;
        private PictureBox pictureBox1;
    }
}
