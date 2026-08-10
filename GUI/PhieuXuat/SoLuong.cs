using System;
using QuanLyGiay.Helpers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyGiay.BLL;
using QuanLyGiay.Models;
namespace QuanLyGiay.GUI
{
    public partial class SoLuong : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

        public int SoLuongSanPham { get; set; }
        public SoLuong()
        {
            InitializeComponent();
            ThemeHelper.Apply(this);
        }

        private void SoLuong_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return; 
            }
            else
            {
                this.Close(); 
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int input = 0;
            try
            {
                input = int.Parse(txtSoluong.Text.Trim());
            }
            catch (Exception)
            {

                MessageBox.Show("Số lượng không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            if(input <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SoLuongSanPham = input; 
            this.Close(); 
        }

        private void SoLuong_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }
    }
}
