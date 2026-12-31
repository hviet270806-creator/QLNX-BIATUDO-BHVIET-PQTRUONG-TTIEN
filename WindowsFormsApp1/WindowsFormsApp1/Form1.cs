using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class NhanVien : Form
    {
        private static string duongDan = ;
        SqlConnection ketNoi;

        public NhanVien()
        {
            InitializeComponent();
            ketNoi = new SqlConnection(duongDan);
            HienThiNhanVien();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
        private void Form1(object sender, EventArgs e)
        {
            string cauLenh = "SELECT * FROM NHANVIEN ";
            SqlCommand thucHien = new SqlCommand();
            DataTable bang = new DataTable();
            ketNoi.Open();
            SqlDataReader docDuLieu = thucHien.ExecuteReader();
            bang.Load(docDuLieu);
            ketNoi.Close();
            dgvNhanVien.DataSource = bang;
        }
        private void Them()
        {
            string cauLenh = "insert into NHANVIEN() ";
            SqlCommand thucHien = new SqlCommand(cauLenh, ketNoi);
            thucHien.Parameters.AddWithValue("@HoTen", textBox1_TextChanged.Text);
            ...;
            ketNoi.Open();
            int soDongDaThem = thucHien.ExecuteNonQuery();
            ketNoi.Close();
            if (soDongDaThem > 0)
                MessageBox.Show("Them thanh cong");
            else
                MessageBox.Show("Them that bai");
               
        }
        private void HienThiNhanVien()
        {
            dgvNhanVien.Rows.Clear();

            dgvNhanVien.Rows.Add(
                "1",
                "Nguyễn Văn An",
                "0901000001",
                "01/03/2024",
                "Quản lý",
                "Quản lý",
                "Đang làm"
            );

            dgvNhanVien.Rows.Add(
                "2",
                "Trần Thị Bình",
                "0901000002",
                "15/03/2024",
                "Thu ngân",
                "Thu ngân",
                "Đang làm"
            );

            dgvNhanVien.Rows.Add(
                "3",
                "Lê Minh Cường",
                "0901000003",
                "01/04/2024",
                "Phục vụ bàn",
                "Phục vụ",
                "Đang làm"
            );

            dgvNhanVien.Rows.Add(
                "4",
                "Phạm Thu Dung",
                "0901000004",
                "10/04/2024",
                "Phục vụ bàn",
                "Phục vụ",
                "Đang làm"
            );

            dgvNhanVien.Rows.Add(
                "5",
                "Hoàng Văn Em",
                "0901000005",
                "05/05/2024",
                "Phục vụ bia",
                "Phục vụ",
                "Đang làm"
            );
        }
    }
}
