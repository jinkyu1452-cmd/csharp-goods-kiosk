using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace first_project_g
{
    public partial class Form_MainShop : Form
    {
        public Form_MainShop()
        {
            InitializeComponent();
        }

        private void btnOpenFittingRoom_Click(object sender, EventArgs e)
        {
            Form_FittingRoom fittingRoom = new Form_FittingRoom();
            fittingRoom.ShowDialog();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("흰색 무지 반팔티", 16000, pictureBox4.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 우산", 18000, pictureBox10.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("검은색 버킷햇", 23000, pictureBox7.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        public static class GlobalCart
        {
            public static List<CartItem> Items = new List<CartItem>();
        }

        public static class GlobalOrder
        {
            public static List<OrderRecord> History = new List<OrderRecord>();
        }

        public class OrderRecord
        {
            public string BuyerName { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public string ItemList { get; set; }
            public string TotalPrice { get; set; }
            public string Status { get; set; }
            public Image OrderImage { get; set; }
        }

        public class CartItem
        {
            public string Name { get; set; }
            public int Price { get; set; }
            public int Quantity { get; set; }
            public Image ItemImage { get; set; }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("빨간색 볼캡", 19000, pictureBox1.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("노란색 비니", 23000, pictureBox2.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("네이비 후드티", 38000, pictureBox3.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("클래식 청자켓", 62000, pictureBox6.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("클래식 청바지", 37000, pictureBox5.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("검은색 슬랙스", 42000, pictureBox8.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("황토색 카고바지", 38000, pictureBox9.Image, true);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                string finalName = detailModal.ItemName;
                if (detailModal.SelectedSize != "")
                {
                    finalName = $"{detailModal.ItemName} [{detailModal.SelectedSize}]";
                }

                CartItem newItem = new CartItem()
                {
                    Name = finalName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("니아 피규어", 48000, pictureBox20.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox24_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("사샤 피규어", 48000, pictureBox24.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox23_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("마리 피규어", 48000, pictureBox23.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox21_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 피규어 세트", 32000, pictureBox21.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 보조 베터리", 36000, pictureBox11.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 어뎁터", 20000, pictureBox13.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("니나브 장패드", 20000, pictureBox12.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("쿠르잔 장패드", 20000, pictureBox14.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 목베개", 25000, pictureBox15.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox27_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 머그컵", 17000, pictureBox27.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox26_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 인형vr.1", 24000, pictureBox26.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void pictureBox25_Click(object sender, EventArgs e)
        {
            Form_ProductDetail detailModal = new Form_ProductDetail("모코코 인형vr.2", 24000, pictureBox25.Image);
            detailModal.ShowDialog();

            if (detailModal.IsConfirmed == true)
            {
                CartItem newItem = new CartItem()
                {
                    Name = detailModal.ItemName,
                    Price = detailModal.ItemPrice,
                    Quantity = detailModal.Quantity
                };

                GlobalCart.Items.Add(newItem);
                MessageBox.Show($"{newItem.Name} {newItem.Quantity}개가 장바구니에 담겼습니다!", "담기 완료");
            }
        }

        private void RefreshCartUI()
        {
            lvCart.Items.Clear();
            int totalAmount = 0;

            foreach (CartItem item in GlobalCart.Items)
            {
                totalAmount += (item.Price * item.Quantity);

                string[] rowData = {
                    item.Name,
                    $"{item.Price:N0}원",
                    $"{item.Quantity}개"
                };

                ListViewItem lvi = new ListViewItem(rowData);
                lvCart.Items.Add(lvi);
            }

            lblTotal.Text = $"{totalAmount:N0} 원";
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab.Text.Contains("장바구니"))
            {
                RefreshCartUI();
            }
            else if (tabControl1.SelectedTab.Text.Contains("주문"))
            {
                RefreshOrderHistoryUI();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvCart.SelectedItems.Count > 0)
            {
                int selectedIndex = lvCart.SelectedIndices[0];
                GlobalCart.Items.RemoveAt(selectedIndex);
                RefreshCartUI();
            }
            else
            {
                MessageBox.Show("삭제할 상품을 먼저 클릭해서 선택해 주세요.", "알림");
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (GlobalCart.Items.Count == 0)
            {
                MessageBox.Show("장바구니가 비어있습니다. 상품을 먼저 담아주세요!", "알림");
                return;
            }

            Form_ShippingInfo shippingForm = new Form_ShippingInfo();
            shippingForm.ShowDialog();

            if (shippingForm.IsConfirmed == true)
            {
                int finalTotal = 0;
                foreach (CartItem item in GlobalCart.Items)
                {
                    finalTotal += (item.Price * item.Quantity);
                }

                Form_Checkout checkoutModal = new Form_Checkout(finalTotal, shippingForm.FinalAddressInfo);
                checkoutModal.ShowDialog();

                if (checkoutModal.IsPaid == true)
                {
                    string itemsSummary = "";
                    int totalTypes = GlobalCart.Items.Count;
                    int displayLimit = Math.Min(3, totalTypes);

                    for (int i = 0; i < displayLimit; i++)
                    {
                        CartItem item = GlobalCart.Items[i];
                        itemsSummary += $"{item.Name}({item.Quantity}개)";

                        if (i < displayLimit - 1)
                        {
                            itemsSummary += ", ";
                        }
                    }

                    if (totalTypes > 3)
                    {
                        itemsSummary += $" 외 {totalTypes - 3}건";
                    }

                    OrderRecord newOrder = new OrderRecord()
                    {
                        BuyerName = shippingForm.BuyerName,
                        Phone = shippingForm.Phone,
                        Address = shippingForm.Address,
                        ItemList = itemsSummary,
                        TotalPrice = $"{finalTotal:N0}원",
                        Status = $"결제 완료 ({checkoutModal.UsedPaymentMethod})"
                    };

                    GlobalOrder.History.Add(newOrder);

                    GlobalCart.Items.Clear();
                    RefreshCartUI();

                    tabControl1.SelectedIndex = 0;
                }
            }
        }

        private void RefreshOrderHistoryUI()
        {
            flpOrders.Controls.Clear();

            foreach (OrderRecord order in GlobalOrder.History)
            {
                UC_OrderCard card = new UC_OrderCard();

                card.SetOrderData(
                    DateTime.Now.ToString("yyyy. M. d"),
                    order.Status,
                    order.ItemList,
                    order.TotalPrice,
                    order.BuyerName,
                    order.Phone,
                    order.Address
                );

                flpOrders.Controls.Add(card);
            }
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://brand.naver.com/lostark/products/13527326929?NaPm=ct%3D1jvg4qjki%7Cci%3Dshopn%7Ctr%3Dmktlnk%7Chk%3De97a1ab2ed4cbf7e63bd363d7ab8b3e6861459d8%7Ctrx%3Dundefined") { UseShellExecute = true });
        }

        private void pictureBox22_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://brand.naver.com/lostark/products/13366004870") { UseShellExecute = true });
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://brand.naver.com/lostark/products/13359952431") { UseShellExecute = true });
        }

        private void Form_MainShop_Load(object sender, EventArgs e)
        {
            string videoPath = Path.Combine(Application.StartupPath, "Images", "lost add.mp4");

            if (File.Exists(videoPath))
            {
                axWindowsMediaPlayer1.uiMode = "none";
                axWindowsMediaPlayer1.stretchToFit = true;
                axWindowsMediaPlayer1.settings.autoStart = true;
                axWindowsMediaPlayer1.settings.volume = 0;
                axWindowsMediaPlayer1.settings.setMode("loop", true);
                axWindowsMediaPlayer1.URL = videoPath;
            }
        }

        private void pictureBox29_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://lostark.game.onstove.com/Event/DressRoom/260722") { UseShellExecute = true });
        }

        private void pictureBox28_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://lostark.game.onstove.com/Main") { UseShellExecute = true });
        }
    }
}