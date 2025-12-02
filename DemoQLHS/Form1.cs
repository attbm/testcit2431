using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoQLHS
{
    public partial class Form1 : Form
    {
        List<HocSinh> dshs = new List<HocSinh>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dshs.Add(new HocSinh("Nguyễn Văn An", "10A2", 8,9));
            dshs.Add(new HocSinh("Lê Thị Bình", "10A2", 8, 9));
            dshs.Add(new HocSinh("Trần Công Danh", "10A2", 8, 9));
            dshs.Add(new HocSinh("Bùi Bài Bình", "10A2", 8, 9));
            dshs.Add(new HocSinh("Hoàng Ngọc Nam", "10A2", 8, 9));
            dshs.Add(new HocSinh("Võ Văn Quang", "10A2", 8, 9));

            dataGridView1.DataSource = dshs;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String tenCanTim = txtTimKiem.Text;
            if(tenCanTim.Length == 0)
            {
                dataGridView1.DataSource = dshs;
                return;
            }

            List<HocSinh> listKetQua = new List<HocSinh>();
            foreach (HocSinh hs in dshs)
            {
                if (hs.hoTen == tenCanTim)
                    //add vào list kết quả
                    listKetQua.Add(hs);
            }
            dataGridView1.DataSource = listKetQua;

        }
    }
}
