namespace first_project_g
{
    partial class Form_ProductDetail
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
            pictureBox1 = new PictureBox();
            lblName = new Label();
            lblPrice = new Label();
            numQuantity = new NumericUpDown();
            btnAddToCart = new Button();
            lblSize = new Label();
            cboSize = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(311, 313);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = SystemColors.ActiveCaptionText;
            lblName.Font = new Font("Microsoft Sans Serif", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            lblName.ForeColor = SystemColors.ButtonHighlight;
            lblName.Location = new Point(332, 29);
            lblName.Name = "lblName";
            lblName.Size = new Size(76, 24);
            lblName.TabIndex = 1;
            lblName.Text = "상품 이름";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = SystemColors.ActiveCaptionText;
            lblPrice.Font = new Font("Microsoft Sans Serif", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            lblPrice.ForeColor = SystemColors.ButtonHighlight;
            lblPrice.Location = new Point(332, 110);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(76, 24);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "상품 가격";
            // 
            // numQuantity
            // 
            numQuantity.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            numQuantity.Location = new Point(381, 214);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(89, 31);
            numQuantity.TabIndex = 2;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddToCart
            // 
            btnAddToCart.BackColor = Color.Black;
            btnAddToCart.Font = new Font("Microsoft Sans Serif", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddToCart.ForeColor = SystemColors.ButtonHighlight;
            btnAddToCart.Location = new Point(351, 275);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(139, 48);
            btnAddToCart.TabIndex = 3;
            btnAddToCart.Text = "장바구니 담기";
            btnAddToCart.UseVisualStyleBackColor = false;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.BackColor = SystemColors.ActiveCaptionText;
            lblSize.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblSize.ForeColor = SystemColors.ButtonHighlight;
            lblSize.Location = new Point(332, 179);
            lblSize.Name = "lblSize";
            lblSize.Size = new Size(43, 15);
            lblSize.TabIndex = 4;
            lblSize.Text = "사이즈";
            // 
            // cboSize
            // 
            cboSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSize.FormattingEnabled = true;
            cboSize.Items.AddRange(new object[] { "S", "M", "L", "XL", "XXL" });
            cboSize.Location = new Point(381, 176);
            cboSize.Name = "cboSize";
            cboSize.Size = new Size(89, 23);
            cboSize.TabIndex = 5;
            // 
            // Form_ProductDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(540, 335);
            Controls.Add(cboSize);
            Controls.Add(lblSize);
            Controls.Add(btnAddToCart);
            Controls.Add(numQuantity);
            Controls.Add(lblPrice);
            Controls.Add(lblName);
            Controls.Add(pictureBox1);
            Name = "Form_ProductDetail";
            Text = "Form_ProductDetail";
            Load += Form_ProductDetail_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblName;
        private Label lblPrice;
        private NumericUpDown numQuantity;
        private Button btnAddToCart;
        private Label lblSize;
        private ComboBox cboSize;
    }
}