namespace bai01_tinhtoan
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            lstLichSu = new ListBox();
            lblKetQua = new Label();
            label4 = new Label();
            btnXoaLichSu = new Button();
            SuspendLayout();
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(238, 40);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(451, 23);
            txtSo1.TabIndex = 0;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(238, 91);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(451, 23);
            txtSo2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(172, 43);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 2;
            label1.Text = "Số thứ 1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(172, 94);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 3;
            label2.Text = "Số thứ 2:";
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCong.Location = new Point(172, 147);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(112, 81);
            btnCong.TabIndex = 4;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTru.Location = new Point(303, 147);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(113, 81);
            btnTru.TabIndex = 5;
            btnTru.Text = "−";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhan.Location = new Point(439, 147);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(112, 81);
            btnNhan.TabIndex = 6;
            btnNhan.Text = "×";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChia.Location = new Point(577, 147);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(112, 81);
            btnChia.TabIndex = 7;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(172, 334);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(517, 79);
            lstLichSu.TabIndex = 8;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKetQua.ForeColor = Color.CornflowerBlue;
            lblKetQua.Location = new Point(172, 246);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(30, 20);
            lblKetQua.TabIndex = 9;
            lblKetQua.Text = "---";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(172, 307);
            label4.Name = "label4";
            label4.Size = new Size(106, 15);
            label4.TabIndex = 10;
            label4.Text = "Lịch sử tính toán:";
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(596, 264);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(93, 31);
            btnXoaLichSu.TabIndex = 11;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnXoaLichSu);
            Controls.Add(label4);
            Controls.Add(lblKetQua);
            Controls.Add(lstLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Name = "Form1";
            Text = "Máy Tính 4 Phép Tính";
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void btnPhepTinh_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TextBox txtSo1;
        private TextBox txtSo2;
        private Label label1;
        private Label label2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private ListBox lstLichSu;
        private Label lblKetQua;
        private Label label4;
        private Button btnXoaLichSu;
    }
}