using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace first_project_g
{
    public partial class Form_ProductDetail : Form
    {
        public string ItemName { get; set; }
        public int ItemPrice { get; set; }
        public int Quantity { get; set; }
        public Image ItemPic { get; set; }
        public bool IsConfirmed { get; set; } = false;


        public string SelectedSize { get; set; } = "";

        private bool IsClothingItem = false;

    
        public Form_ProductDetail(string name, int price, Image img, bool isClothing = false)
        {
            InitializeComponent();
            ItemName = name;
            ItemPrice = price;
            ItemPic = img;
            IsClothingItem = isClothing; 
        }



        private void Form_ProductDetail_Load(object sender, EventArgs e)
        {
            lblName.Text = ItemName;
            lblPrice.Text = $"{ItemPrice:N0}원";
            pictureBox1.Image = ItemPic;

         
            if (IsClothingItem == true)
            {
                lblSize.Visible = true;
                cboSize.Visible = true;
            }
            else
            {
                lblSize.Visible = false;
                cboSize.Visible = false;
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
           
            if (IsClothingItem == true && cboSize.SelectedIndex == -1)
            {
                MessageBox.Show("사이즈를 선택해 주세요!", "알림");
                return; 
            }

            
            if (IsClothingItem == true)
            {
                SelectedSize = cboSize.SelectedItem.ToString();
            }

            Quantity = (int)numQuantity.Value;
            IsConfirmed = true;
            this.Close();
        }
    }
}
