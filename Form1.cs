using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calcu_lec2
{
    public partial class frm_calculator : Form
    {
        public frm_calculator()
        {
            InitializeComponent();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_v1.Text == "" || txt_v2.Text == "")
            {
                MessageBox.Show("please enter value ");
            }
            else
            {
                txt_result.Text = Convert.ToString(Convert.ToInt32(txt_v1.Text) + Convert.ToInt32(txt_v2.Text));
            }
        }


        private void btn_sub_Click(object sender, EventArgs e)
        {
            if (txt_v1.Text == "" || txt_v2.Text == "")
            {
                MessageBox.Show("please enter value ");
            }

            else
            {
                txt_result.Text = Convert.ToString(Convert.ToInt32(txt_v1.Text) - Convert.ToInt32(txt_v2.Text));
            }
        }

        private void btn_mult_Click(object sender, EventArgs e)
        {
            if (txt_v1.Text == "" || txt_v2.Text == "")
            {
                MessageBox.Show("please enter value ");
            }
            else
            {
                txt_result.Text = Convert.ToString(Convert.ToInt32(txt_v1.Text) * Convert.ToInt32(txt_v2.Text));
            }
        }

        private void btn_divide_Click(object sender, EventArgs e)
        {
            if (txt_v1.Text == "" || txt_v2.Text == "")
            {
                MessageBox.Show("please enter value ");
            }

            else
            {
                txt_result.Text = Convert.ToString(Convert.ToInt32(txt_v1.Text) / Convert.ToInt32(txt_v2.Text));
            }
        }

        private void txt_v1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txt_v1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsDigit(ch) && ch!= 8)
            {
                e.Handled = true;
            }
        }

        private void txt_v2_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (!char.IsDigit(ch) && ch != 8)
            {
                e.Handled = true;
            }
        }

        private void lbl_val2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
