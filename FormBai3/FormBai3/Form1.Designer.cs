namespace FormBai3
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
            txtSoNhap = new TextBox();
            cboDanhSachSo = new ComboBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            btnSLCacUocSoChan = new Button();
            btnTongUocSo = new Button();
            btnSLCacUocSoNguyenTo = new Button();
            lstUocSo = new ListBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 24);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "Nhập Số";
            // 
            // txtSoNhap
            // 
            txtSoNhap.Location = new Point(48, 56);
            txtSoNhap.Name = "txtSoNhap";
            txtSoNhap.Size = new Size(100, 23);
            txtSoNhap.TabIndex = 1;
            // 
            // cboDanhSachSo
            // 
            cboDanhSachSo.FormattingEnabled = true;
            cboDanhSachSo.Location = new Point(48, 99);
            cboDanhSachSo.Name = "cboDanhSachSo";
            cboDanhSachSo.Size = new Size(192, 23);
            cboDanhSachSo.TabIndex = 2;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(165, 56);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(75, 23);
            btnCapNhat.TabIndex = 3;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(165, 233);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 4;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnSLCacUocSoChan
            // 
            btnSLCacUocSoChan.Location = new Point(260, 204);
            btnSLCacUocSoChan.Name = "btnSLCacUocSoChan";
            btnSLCacUocSoChan.Size = new Size(171, 23);
            btnSLCacUocSoChan.TabIndex = 5;
            btnSLCacUocSoChan.Text = "Số lượng các ước số chẵn";
            btnSLCacUocSoChan.UseVisualStyleBackColor = true;
            // 
            // btnTongUocSo
            // 
            btnTongUocSo.Location = new Point(260, 175);
            btnTongUocSo.Name = "btnTongUocSo";
            btnTongUocSo.Size = new Size(139, 23);
            btnTongUocSo.TabIndex = 6;
            btnTongUocSo.Text = "Tổng các ước số";
            btnTongUocSo.UseVisualStyleBackColor = true;
            // 
            // btnSLCacUocSoNguyenTo
            // 
            btnSLCacUocSoNguyenTo.Location = new Point(262, 233);
            btnSLCacUocSoNguyenTo.Name = "btnSLCacUocSoNguyenTo";
            btnSLCacUocSoNguyenTo.Size = new Size(201, 23);
            btnSLCacUocSoNguyenTo.TabIndex = 7;
            btnSLCacUocSoNguyenTo.Text = "Số lượng các ước số nguyên tố";
            btnSLCacUocSoNguyenTo.UseVisualStyleBackColor = true;
            btnSLCacUocSoNguyenTo.Click += button5_Click;
            // 
            // lstUocSo
            // 
            lstUocSo.FormattingEnabled = true;
            lstUocSo.ItemHeight = 15;
            lstUocSo.Items.AddRange(new object[] { "1", "2", "4", "5", "10" });
            lstUocSo.Location = new Point(260, 56);
            lstUocSo.Name = "lstUocSo";
            lstUocSo.Size = new Size(120, 109);
            lstUocSo.TabIndex = 8;
            lstUocSo.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(262, 23);
            label2.Name = "label2";
            label2.Size = new Size(121, 15);
            label2.TabIndex = 9;
            label2.Text = "Danh sách các ước số";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(705, 450);
            Controls.Add(label2);
            Controls.Add(lstUocSo);
            Controls.Add(btnSLCacUocSoNguyenTo);
            Controls.Add(btnTongUocSo);
            Controls.Add(btnSLCacUocSoChan);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(cboDanhSachSo);
            Controls.Add(txtSoNhap);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSoNhap;
        private ComboBox cboDanhSachSo;
        private Button btnCapNhat;
        private Button btnThoat;
        private Button btnSLCacUocSoChan;
        private Button btnTongUocSo;
        private Button btnSLCacUocSoNguyenTo;
        private ListBox lstUocSo;
        private Label label2;
    }
}
