using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace first_project_g
{
    public partial class Form_ShippingInfo : Form
    {
        public bool IsConfirmed { get; set; } = false;
        public string FinalAddressInfo { get; set; } = "";
        public string BuyerName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";

        public Form_ShippingInfo()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (txtName.Text == "" || txtAddress.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("배송 정보를 모두 빠짐없이 입력해 주세요!", "입력 오류");
                return;
            }


            DialogResult result = MessageBox.Show(
                "입력하신 배송지 정보는 결제 완료 후 수정할 수 없습니다.\n입력하신 정보가 정확한지 다시 한번 확인해 주시겠습니까?\n\n(예: 결제 진행 / 아니오: 정보 다시 확인)",
                "배송지 정보 확인",
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Warning   
            );

          
            if (result == DialogResult.No)
            {
                return; 
            }

         
            BuyerName = txtName.Text;
            Address = txtAddress.Text;
            Phone = txtPhone.Text;

            FinalAddressInfo = $"받는 분: {txtName.Text}\n주소: {txtAddress.Text}\n연락처: {txtPhone.Text}";

            IsConfirmed = true;
            this.Close();
        }
    }
}
