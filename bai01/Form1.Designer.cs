namespace Bai01
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtSo1 = new TextBox();
            label2 = new Label();
            txtSo2 = new TextBox();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            lblKetQua = new Label();
            btnXoaLichSu = new Button();
            lblLichSu = new Label();
            lstLichSu = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 33);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1:";
            // 
            // txtSo1
            // 
            txtSo1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSo1.Location = new Point(124, 30);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(228, 23);
            txtSo1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 73);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 2;
            label2.Text = "Số thứ 2:";
            // 
            // txtSo2
            // 
            txtSo2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSo2.Location = new Point(124, 70);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(228, 23);
            txtSo2.TabIndex = 3;
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCong.Location = new Point(32, 114);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(71, 44);
            btnCong.TabIndex = 4;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTru.Location = new Point(115, 114);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(71, 44);
            btnTru.TabIndex = 5;
            btnTru.Text = "−";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNhan.Location = new Point(198, 114);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(71, 44);
            btnNhan.TabIndex = 6;
            btnNhan.Text = "×";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnChia.Location = new Point(281, 114);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(71, 44);
            btnChia.TabIndex = 7;
            btnChia.Text = "÷";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblKetQua.ForeColor = Color.FromArgb(0, 102, 255);
            lblKetQua.Location = new Point(32, 182);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(59, 17);
            lblKetQua.TabIndex = 8;
            lblKetQua.Text = "Kết quả:";
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoaLichSu.Location = new Point(262, 176);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(90, 30);
            btnXoaLichSu.TabIndex = 9;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // lblLichSu
            // 
            lblLichSu.AutoSize = true;
            lblLichSu.Location = new Point(32, 222);
            lblLichSu.Name = "lblLichSu";
            lblLichSu.Size = new Size(98, 15);
            lblLichSu.TabIndex = 10;
            lblLichSu.Text = "Lịch sử tính toán:";
            // 
            // lstLichSu
            // 
            lstLichSu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(32, 244);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(320, 139);
            lstLichSu.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 415);
            Controls.Add(lstLichSu);
            Controls.Add(lblLichSu);
            Controls.Add(btnXoaLichSu);
            Controls.Add(lblKetQua);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(txtSo2);
            Controls.Add(label2);
            Controls.Add(txtSo1);
            Controls.Add(label1);
            MinimumSize = new Size(400, 454);
            Name = "Form1";
            Text = "Máy Tính 4 Phép Tính";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSo1;
        private Label label2;
        private TextBox txtSo2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Label lblKetQua;
        private Button btnXoaLichSu;
        private Label lblLichSu;
        private ListBox lstLichSu;
    }
}
