using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Bai00_ttsv
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_xacnhan_Click(object sender, EventArgs e)
        { 
            string hoTen = textBox1.Text.Trim();
            if (hoTen == "")
            {
                MessageBox.Show("Vui lòng nhập họ và tên!");
                textBox1.Focus();
                return;
            }

         
            string gioiTinh = "";
            if (radioButton1.Checked)
                gioiTinh = "Nam";
            else if (radioButton2.Checked)
                gioiTinh = "Nữ";
            else
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return;
            }

            
            string ngaySinh = dateTimePicker1.Value.ToString("dd/MM/yyyy");

            
            List<string> dsSoThich = new List<string>();
            if (checkBox1.Checked) dsSoThich.Add("Đọc Sách");
            if (checkBox2.Checked) dsSoThich.Add("Thể Thao");
            if (checkBox3.Checked) dsSoThich.Add("Âm Nhạc");

            string soThich = dsSoThich.Count > 0
                ? string.Join(", ", dsSoThich)
                : "Không có";

          
            label7.Text =  {hoTen} - {gioiTinh} - Ngày sinh: {ngaySinh}";
            label8.Text =  {soThich}";
        }
    }
    }
