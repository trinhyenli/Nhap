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
    public partial class Form2 : Form
    //khai báo biến ở đây=> đây là chỗ để khai báo biến toàn cục

    {
        double a, b, c, d,x1,x2;
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txta_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtb_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnend_Click(object sender, EventArgs e)
        {
            this.Close(); //đóng form hiện tại
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnoke_Click(object sender, EventArgs e)
        {
            //khai báo biến a,b,c
            a = Convert.ToDouble(txta.Text);
            b = Convert.ToDouble(txtb.Text);
            c = Convert.ToDouble(txtc.Text);
            d = b * b - 4 * a * c;
            if (d < 0)
                lblkq.Text = "Phương trình vô nghiệm";
            //MessageBox.Show("Phương trình vô nghiệm");
            else if (d == 0)
            {
                double x = -b / (2 * a);
                lblkq.Text = "Phương trình có nghiệm kép x1=x2=" + Math.Round(x1, 1);
                //MessageBox.Show("Phương trình có nghiệm kép x1=x2=" + x);
            }
            else
            {
                double x1 = (-b + Math.Sqrt(d)) / (2 * a);
                double x2 = (-b - Math.Sqrt(d)) / (2 * a);
                lblkq.Text = "Phương trình có hai nghiệm phân biệt x1=" + Math.Round(x1, 1) + " và x2=" + Math.Round(x2, 1);
                //MessageBox.Show("Phương trình có hai nghiệm phân biệt x1=" + x1 + " và x2=" + x2);
            }
        }
    }
}