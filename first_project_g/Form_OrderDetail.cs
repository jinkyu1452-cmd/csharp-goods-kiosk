using System;
using System.Windows.Forms;

namespace first_project_g
{
    public partial class Form_OrderDetail : Form
    {
       
        public Form_OrderDetail(string name, string phone, string address)
        {
            InitializeComponent();

            
            lblName.Text = $"👤 주문자 이름: {name}";
            lblPhone.Text = $"📞 연락처: {phone}";
            lblAddress.Text = $"🏠 배송지 주소: {address}";
        }

       
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

      
    }
}