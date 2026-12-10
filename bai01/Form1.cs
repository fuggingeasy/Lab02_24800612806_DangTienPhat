using System.Collections.Generic;

namespace Bai01
{
    public partial class Form1 : Form
    {
        private List<string> lichSu = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnPhepTinh_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtSo1.Text) ||
                string.IsNullOrWhiteSpace(txtSo2.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ 2 số!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                if (string.IsNullOrWhiteSpace(txtSo1.Text))
                    txtSo1.Focus();
                else
                    txtSo2.Focus();

                return;
            }

            
            bool hopLeSo1 = double.TryParse(txtSo1.Text, out double so1);
            bool hopLeSo2 = double.TryParse(txtSo2.Text, out double so2);
            if (!hopLeSo1 || !hopLeSo2)
            {
                MessageBox.Show(
                    "Vui lòng nhập đúng định dạng số!",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                if (!hopLeSo1)
                    txtSo1.Focus();
                else
                    txtSo2.Focus();

                return;
            }

         
            Button btnDuocBam = (Button)sender;
            string kyHieu = btnDuocBam.Text;
            double ketQua = 0;

      
            switch (kyHieu)
            {
                case "+":
                    ketQua = so1 + so2;
                    break;

                case "−":
                case "-":
                    ketQua = so1 - so2;
                    break;

                case "×":
                case "x":
                case "*":
                    ketQua = so1 * so2;
                    break;

                case "÷":
                case "/":
                    if (so2 == 0)
                    {
                        MessageBox.Show(
                            "Không thể chia cho 0!",
                            "Lỗi tính toán",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        txtSo2.Focus();
                        return;
                    }
                    ketQua = so1 / so2;
                    break;
            }

      
            lblKetQua.Text = $"Kết quả: {so1} {kyHieu} {so2} = {ketQua}";

        
            string dong = $"{so1} {kyHieu} {so2} = {ketQua}";
            lichSu.Add(dong);
            lstLichSu.Items.Insert(0, dong);  
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            if (lichSu.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có lịch sử để xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var ketQuaXacNhan = MessageBox.Show(
                "Bạn có chắc muốn xóa toàn bộ lịch sử tính toán?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQuaXacNhan == DialogResult.Yes)
            {
                lichSu.Clear();
                lstLichSu.Items.Clear();
            }
        }
    }
}
