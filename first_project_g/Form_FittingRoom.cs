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
    public partial class Form_FittingRoom : Form
    {
        public Form_FittingRoom()
        {
            InitializeComponent();
        }

        private void Form_FittingRoom_Load(object sender, EventArgs e)
        {
      
            cbHat.Items.Clear();
            cbTop.Items.Clear();
            cbBottom.Items.Clear();

            cbHat.Items.AddRange(new string[] { "선택 안 함", "빨간 야구 모자", "검은색 버킷햇", "노란색 비니" });
            cbTop.Items.AddRange(new string[] { "선택 안 함", "무지 흰색 반팔", "네이비 후드티", "연청 데님 자켓" });
            cbBottom.Items.AddRange(new string[] { "선택 안 함", "클래식 청바지", "블랙 슬랙스", "베이지 카고 바지" });

         
            cbHat.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
            cbTop.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
            cbBottom.SelectedIndexChanged += ComboBox_SelectedIndexChanged;

        
            cbHat.SelectedIndex = 0;
            cbTop.SelectedIndex = 0;
            cbBottom.SelectedIndex = 0;
        }

   
        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbHat.SelectedIndex == -1 || cbTop.SelectedIndex == -1 || cbBottom.SelectedIndex == -1)
            {
                return;
            }

            int h = cbHat.SelectedIndex;
            int t = cbTop.SelectedIndex;
            int b = cbBottom.SelectedIndex;

            string fileName = $"fit_{h}_{t}_{b}.png";
            string filePath = Path.Combine(Application.StartupPath, "Images", fileName);

            if (File.Exists(filePath))
            {
                pbFitting.ImageLocation = filePath;
            }
            else
            {
                pbFitting.Image = null;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
        
            this.Close();
        }
    }
}
