using System;
using System.Windows.Forms;

namespace first_project_g
{
    public partial class Form_Checkout : Form
    {
        public bool IsPaid { get; set; } = false;
        public string UsedPaymentMethod { get; set; } = "";

        public Form_Checkout(int totalAmount, string addressInfo)
        {
            InitializeComponent();

          
        }

   
        private void ProcessPayment(string paymentMethod)
        {
            MessageBox.Show($"{paymentMethod}(으)로 결제가 완료되었습니다!\n입력하신 주소로 안전하게 배송해 드리겠습니다.", "결제 완료");

      
            UsedPaymentMethod = paymentMethod;

            IsPaid = true;
            this.Close();
        }

        private void btnPayCard_Click(object sender, EventArgs e)
        {
            ProcessPayment("신용/체크카드");
        }

        private void btnPayKakao_Click(object sender, EventArgs e)
        {
            ProcessPayment("카카오페이");
        }

        private void btnPayNaver_Click(object sender, EventArgs e)
        {
            ProcessPayment("네이버페이");
        }

        private void btnPayToss_Click(object sender, EventArgs e)
        {
            ProcessPayment("토스페이");
        }
    }
}