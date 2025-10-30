using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int sum = 0;

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                sum += 100000;
                textBox1.Text = sum.ToString();
                sum = 0;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                sum += 150000;
                textBox1.Text = sum.ToString();
                sum = 0;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                sum += 250000;
                textBox1.Text = sum.ToString();
                sum = 0;
            }
        }
       
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
 
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (checkBox4.Checked)
            {
                sum += 5000;
            }
            if (checkBox5.Checked)
            {
                sum += 10000;
            }
            if (checkBox6.Checked)
            {
                sum += 15000;
            }
            if (radioButton1.Checked)
            {
                sum += 100000;
            }
            if (radioButton2.Checked)
            {
                sum += 150000;
            }
            if (radioButton3.Checked)
            {
                sum += 250000;
            }
            else
            {
                textBox1.Text = ("Ты ничего не выбрал");
            }
            textBox1.Text = sum.ToString();
            sum = 0;
        }
    }
}
