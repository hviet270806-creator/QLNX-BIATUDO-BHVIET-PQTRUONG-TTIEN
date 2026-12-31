namespace WindowsFormsApp1
{
    partial class NhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.TieuDe = new System.Windows.Forms.Label();
            this.MoTa = new System.Windows.Forms.Label();
            this.MaNV = new System.Windows.Forms.Label();
            this.HoTen = new System.Windows.Forms.Label();
            this.LienHe = new System.Windows.Forms.Label();
            this.NgayVaoLam = new System.Windows.Forms.Label();
            this.textMaNV = new System.Windows.Forms.TextBox();
            this.textHoTen = new System.Windows.Forms.TextBox();
            this.textLienHe = new System.Windows.Forms.TextBox();
            this.textNgayVaoLam = new System.Windows.Forms.TextBox();
            this.buttonThem = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.ChucVu = new System.Windows.Forms.Label();
            this.BoPhan = new System.Windows.Forms.Label();
            this.TrangThai = new System.Windows.Forms.Label();
            this.textBoxBoPhan = new System.Windows.Forms.TextBox();
            this.radioButtonDangLam = new System.Windows.Forms.RadioButton();
            this.radioButtonNghiViec = new System.Windows.Forms.RadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.ColumnMaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnLienHe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnNgayVaoLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnBoPhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // TieuDe
            // 
            this.TieuDe.AutoSize = true;
            this.TieuDe.BackColor = System.Drawing.Color.White;
            this.TieuDe.Font = new System.Drawing.Font("Arial", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TieuDe.Location = new System.Drawing.Point(45, 25);
            this.TieuDe.Name = "TieuDe";
            this.TieuDe.Size = new System.Drawing.Size(279, 40);
            this.TieuDe.TabIndex = 0;
            this.TieuDe.Text = "Hồ sơ nhân viên";
            this.TieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MoTa
            // 
            this.MoTa.AutoSize = true;
            this.MoTa.Location = new System.Drawing.Point(49, 65);
            this.MoTa.Name = "MoTa";
            this.MoTa.Size = new System.Drawing.Size(498, 16);
            this.MoTa.TabIndex = 1;
            this.MoTa.Text = "Cách nhập: nhập tay hoặc nhập đơn sách từ file Excel. Bộ phận tự hiện theo chức v" +
    "ụ.";
            // 
            // MaNV
            // 
            this.MaNV.AutoSize = true;
            this.MaNV.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaNV.Location = new System.Drawing.Point(45, 120);
            this.MaNV.Name = "MaNV";
            this.MaNV.Size = new System.Drawing.Size(122, 22);
            this.MaNV.TabIndex = 2;
            this.MaNV.Text = "Mã nhân viên:";
            this.MaNV.Click += new System.EventHandler(this.label1_Click);
            // 
            // HoTen
            // 
            this.HoTen.AutoSize = true;
            this.HoTen.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HoTen.Location = new System.Drawing.Point(45, 168);
            this.HoTen.Name = "HoTen";
            this.HoTen.Size = new System.Drawing.Size(68, 22);
            this.HoTen.TabIndex = 3;
            this.HoTen.Text = "Họ tên:";
            // 
            // LienHe
            // 
            this.LienHe.AutoSize = true;
            this.LienHe.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LienHe.Location = new System.Drawing.Point(45, 216);
            this.LienHe.Name = "LienHe";
            this.LienHe.Size = new System.Drawing.Size(79, 22);
            this.LienHe.TabIndex = 4;
            this.LienHe.Text = "Liên Hệ:";
            this.LienHe.Click += new System.EventHandler(this.label3_Click);
            // 
            // NgayVaoLam
            // 
            this.NgayVaoLam.AutoSize = true;
            this.NgayVaoLam.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NgayVaoLam.Location = new System.Drawing.Point(45, 264);
            this.NgayVaoLam.Name = "NgayVaoLam";
            this.NgayVaoLam.Size = new System.Drawing.Size(125, 22);
            this.NgayVaoLam.TabIndex = 5;
            this.NgayVaoLam.Text = "Ngày vào làm:";
            this.NgayVaoLam.Click += new System.EventHandler(this.label4_Click);
            // 
            // textMaNV
            // 
            this.textMaNV.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textMaNV.Location = new System.Drawing.Point(203, 120);
            this.textMaNV.Name = "textMaNV";
            this.textMaNV.ReadOnly = true;
            this.textMaNV.Size = new System.Drawing.Size(120, 31);
            this.textMaNV.TabIndex = 6;
            this.textMaNV.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textHoTen
            // 
            this.textHoTen.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textHoTen.Location = new System.Drawing.Point(203, 168);
            this.textHoTen.Name = "textHoTen";
            this.textHoTen.Size = new System.Drawing.Size(200, 31);
            this.textHoTen.TabIndex = 7;
            this.textHoTen.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // textLienHe
            // 
            this.textLienHe.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textLienHe.Location = new System.Drawing.Point(203, 216);
            this.textLienHe.Name = "textLienHe";
            this.textLienHe.Size = new System.Drawing.Size(150, 31);
            this.textLienHe.TabIndex = 8;
            this.textLienHe.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // textNgayVaoLam
            // 
            this.textNgayVaoLam.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textNgayVaoLam.Location = new System.Drawing.Point(203, 264);
            this.textNgayVaoLam.Name = "textNgayVaoLam";
            this.textNgayVaoLam.Size = new System.Drawing.Size(100, 31);
            this.textNgayVaoLam.TabIndex = 9;
            this.textNgayVaoLam.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // buttonThem
            // 
            this.buttonThem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonThem.Location = new System.Drawing.Point(45, 455);
            this.buttonThem.Name = "buttonThem";
            this.buttonThem.Size = new System.Drawing.Size(110, 42);
            this.buttonThem.TabIndex = 10;
            this.buttonThem.Text = "Thêm";
            this.buttonThem.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(165, 455);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(110, 42);
            this.button2.TabIndex = 11;
            this.button2.Text = "Sửa";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(285, 455);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(110, 42);
            this.button3.TabIndex = 12;
            this.button3.Text = "Xóa";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(405, 455);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 42);
            this.button1.TabIndex = 13;
            this.button1.Text = "Lưu";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Quản lí",
            "Thu ngân",
            "Phục vụ bàn",
            "Phục vụ bia"});
            this.comboBox1.Location = new System.Drawing.Point(203, 307);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(150, 33);
            this.comboBox1.TabIndex = 14;
            // 
            // ChucVu
            // 
            this.ChucVu.AutoSize = true;
            this.ChucVu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChucVu.Location = new System.Drawing.Point(45, 312);
            this.ChucVu.Name = "ChucVu";
            this.ChucVu.Size = new System.Drawing.Size(82, 22);
            this.ChucVu.TabIndex = 15;
            this.ChucVu.Text = "Chức vụ:";
            // 
            // BoPhan
            // 
            this.BoPhan.AutoSize = true;
            this.BoPhan.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BoPhan.Location = new System.Drawing.Point(48, 367);
            this.BoPhan.Name = "BoPhan";
            this.BoPhan.Size = new System.Drawing.Size(81, 22);
            this.BoPhan.TabIndex = 16;
            this.BoPhan.Text = "Bộ phận:";
            // 
            // TrangThai
            // 
            this.TrangThai.AutoSize = true;
            this.TrangThai.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TrangThai.Location = new System.Drawing.Point(45, 414);
            this.TrangThai.Name = "TrangThai";
            this.TrangThai.Size = new System.Drawing.Size(102, 22);
            this.TrangThai.TabIndex = 17;
            this.TrangThai.Text = "Trạng Thái:";
            // 
            // textBoxBoPhan
            // 
            this.textBoxBoPhan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBoPhan.Location = new System.Drawing.Point(203, 367);
            this.textBoxBoPhan.Name = "textBoxBoPhan";
            this.textBoxBoPhan.ReadOnly = true;
            this.textBoxBoPhan.Size = new System.Drawing.Size(120, 31);
            this.textBoxBoPhan.TabIndex = 18;
            // 
            // radioButtonDangLam
            // 
            this.radioButtonDangLam.AutoSize = true;
            this.radioButtonDangLam.Checked = true;
            this.radioButtonDangLam.Location = new System.Drawing.Point(192, 416);
            this.radioButtonDangLam.Name = "radioButtonDangLam";
            this.radioButtonDangLam.Size = new System.Drawing.Size(85, 20);
            this.radioButtonDangLam.TabIndex = 19;
            this.radioButtonDangLam.TabStop = true;
            this.radioButtonDangLam.Text = "Đang làm";
            this.radioButtonDangLam.UseVisualStyleBackColor = true;
            // 
            // radioButtonNghiViec
            // 
            this.radioButtonNghiViec.AutoSize = true;
            this.radioButtonNghiViec.Location = new System.Drawing.Point(330, 416);
            this.radioButtonNghiViec.Name = "radioButtonNghiViec";
            this.radioButtonNghiViec.Size = new System.Drawing.Size(84, 20);
            this.radioButtonNghiViec.TabIndex = 20;
            this.radioButtonNghiViec.Text = "Nghỉ việc";
            this.radioButtonNghiViec.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(525, 455);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(110, 42);
            this.button4.TabIndex = 21;
            this.button4.Text = "Nhập từ Excel";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(720, 455);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(110, 42);
            this.button5.TabIndex = 22;
            this.button5.Text = "Đóng";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnMaNV,
            this.ColumnHoTen,
            this.ColumnLienHe,
            this.ColumnNgayVaoLam,
            this.ColumnChucVu,
            this.ColumnBoPhan,
            this.ColumnTrangThai});
            this.dgvNhanVien.EnableHeadersVisualStyles = false;
            this.dgvNhanVien.Location = new System.Drawing.Point(45, 525);
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.RowHeadersWidth = 51;
            this.dgvNhanVien.RowTemplate.Height = 24;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.Size = new System.Drawing.Size(1420, 280);
            this.dgvNhanVien.TabIndex = 23;
            // 
            // ColumnMaNV
            // 
            this.ColumnMaNV.HeaderText = "Mã NV";
            this.ColumnMaNV.MinimumWidth = 6;
            this.ColumnMaNV.Name = "ColumnMaNV";
            this.ColumnMaNV.ReadOnly = true;
            // 
            // ColumnHoTen
            // 
            this.ColumnHoTen.HeaderText = "Họ tên";
            this.ColumnHoTen.MinimumWidth = 6;
            this.ColumnHoTen.Name = "ColumnHoTen";
            this.ColumnHoTen.ReadOnly = true;
            // 
            // ColumnLienHe
            // 
            this.ColumnLienHe.HeaderText = "Liên Hệ";
            this.ColumnLienHe.MinimumWidth = 6;
            this.ColumnLienHe.Name = "ColumnLienHe";
            this.ColumnLienHe.ReadOnly = true;
            // 
            // ColumnNgayVaoLam
            // 
            this.ColumnNgayVaoLam.HeaderText = "Ngày vào làm";
            this.ColumnNgayVaoLam.MinimumWidth = 6;
            this.ColumnNgayVaoLam.Name = "ColumnNgayVaoLam";
            this.ColumnNgayVaoLam.ReadOnly = true;
            // 
            // ColumnChucVu
            // 
            this.ColumnChucVu.HeaderText = "Chức vụ";
            this.ColumnChucVu.MinimumWidth = 6;
            this.ColumnChucVu.Name = "ColumnChucVu";
            this.ColumnChucVu.ReadOnly = true;
            // 
            // ColumnBoPhan
            // 
            this.ColumnBoPhan.HeaderText = "Bộ phận";
            this.ColumnBoPhan.MinimumWidth = 6;
            this.ColumnBoPhan.Name = "ColumnBoPhan";
            this.ColumnBoPhan.ReadOnly = true;
            // 
            // ColumnTrangThai
            // 
            this.ColumnTrangThai.HeaderText = "Trạng thái";
            this.ColumnTrangThai.MinimumWidth = 6;
            this.ColumnTrangThai.Name = "ColumnTrangThai";
            this.ColumnTrangThai.ReadOnly = true;
            // 
            // NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1582, 853);
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.radioButtonNghiViec);
            this.Controls.Add(this.radioButtonDangLam);
            this.Controls.Add(this.textBoxBoPhan);
            this.Controls.Add(this.TrangThai);
            this.Controls.Add(this.BoPhan);
            this.Controls.Add(this.ChucVu);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.buttonThem);
            this.Controls.Add(this.textNgayVaoLam);
            this.Controls.Add(this.textLienHe);
            this.Controls.Add(this.textHoTen);
            this.Controls.Add(this.textMaNV);
            this.Controls.Add(this.NgayVaoLam);
            this.Controls.Add(this.LienHe);
            this.Controls.Add(this.HoTen);
            this.Controls.Add(this.MaNV);
            this.Controls.Add(this.MoTa);
            this.Controls.Add(this.TieuDe);
            this.MaximumSize = new System.Drawing.Size(1600, 900);
            this.MinimumSize = new System.Drawing.Size(1600, 900);
            this.Name = "NhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TieuDe;
        private System.Windows.Forms.Label MoTa;
        private System.Windows.Forms.Label MaNV;
        private System.Windows.Forms.Label HoTen;
        private System.Windows.Forms.Label LienHe;
        private System.Windows.Forms.Label NgayVaoLam;
        private System.Windows.Forms.TextBox textMaNV;
        private System.Windows.Forms.TextBox textHoTen;
        private System.Windows.Forms.TextBox textLienHe;
        private System.Windows.Forms.TextBox textNgayVaoLam;
        private System.Windows.Forms.Button buttonThem;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label ChucVu;
        private System.Windows.Forms.Label BoPhan;
        private System.Windows.Forms.Label TrangThai;
        private System.Windows.Forms.TextBox textBoxBoPhan;
        private System.Windows.Forms.RadioButton radioButtonDangLam;
        private System.Windows.Forms.RadioButton radioButtonNghiViec;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnMaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnLienHe;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnNgayVaoLam;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnBoPhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnTrangThai;
    }
}

