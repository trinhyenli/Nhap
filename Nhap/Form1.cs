using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhap
{
    public partial class Form1 : Form
    {
        //khai báo ở đây -> toàn cục, dùng lại được nhiều ần
        double a, b, c, d, x1, x2;

        private void txta_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblkq_Click(object sender, EventArgs e)
        {

        }

        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnend_Click(object sender, EventArgs e)
        {
            this.Close(); //đóng form hiện tại
        }

        private void btnok_Click(object sender, EventArgs e)
        {
            //khai báo biến a,b,c
            //gán biến a vào ô textbox
            a = Convert.ToDouble(txta.Text); //biến chữ thành kiểu double
            b = Convert.ToDouble(txtb.Text);
            c = Convert.ToDouble(txtc.Text);
            d = b * b - 4 * a * c;
            if (d < 0)
                lblkq.Text = "Phương trình vô nghiệm"; //hiện lên label
          //  MessageBox.Show("Phương trình vô nghiệm");
            else if (d == 0)
            {
                x1 = x2 = -b / (2 * a);
                lblkq.Text = "Phương trình có nghiệm kép: x1 = x2 = " + Math.Round(x1,1); //làm tròn giá trị
              //  MessageBox.Show("Phương trình có nghiệm kép: x1 = x2 = " + x1);
            }
            else
            {
                x1 = (-b + Math.Sqrt(d)) / (2 * a);
                x2 = (-b - Math.Sqrt(d)) / (2 * a);
                lblkq.Text = "Phương trình có 2 nghiệm phân biệt: x1 = " + Math.Round(x1, 1) + ", x2 = " + Math.Round(x2, 1);
               // MessageBox.Show("Phương trình có 2 nghiệm phân biệt: x1 = " + x1 + ", x2 = " + x2);
            }
        }
    }
}
