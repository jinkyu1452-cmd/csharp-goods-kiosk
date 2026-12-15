using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace first_project_g
{
    public partial class UC_OrderCard : UserControl
    {
     
        private string detailName = "";
        private string detailPhone = "";
        private string detailAddress = "";

        public UC_OrderCard()
        {
            InitializeComponent();
        }

      
        public void SetOrderData(string date, string status, string itemName, string priceInfo, string name, string phone, string address)
        {
            lblDate.Text = $"{date} 주문";
            lblStatus.Text = status;
            lblItemName.Text = itemName;
            lblPriceQty.Text = priceInfo;

          
            detailName = name;
            detailPhone = phone;
            detailAddress = address;
        }

        private void lblShowDetails_Click(object sender, EventArgs e)
        {
           
            Form_OrderDetail detailForm = new Form_OrderDetail(detailName, detailPhone, detailAddress);
            detailForm.ShowDialog();
        }

    }
}