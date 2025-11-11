using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        double operand1, operand2, result;
       

        public Form1()
        {
            InitializeComponent();
        }

        private void btnsub_Click(object sender, EventArgs e)
        {
            operand1 = Convert.ToDouble(txtoperand1.Text);
            operand2 = Convert.ToDouble(txtoperand2.Text);
            result = operand1 - operand2;
            txtresult.Text = result.ToString();
        }

        private void btnmul_Click(object sender, EventArgs e)
        {
            operand1 = Convert.ToDouble(txtoperand1.Text);
            operand2 = Convert.ToDouble(txtoperand2.Text);
            result = operand1 * operand2;
            txtresult.Text = result.ToString();
        }

        private void btndivide_Click(object sender, EventArgs e)
        {
            operand1 = Convert.ToDouble(txtoperand1.Text);
            operand2 = Convert.ToDouble(txtoperand2.Text);
            result = operand1 / operand2;
            txtresult.Text = result.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome to Simple Calculator");
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            operand1= Convert.ToDouble(txtoperand1.Text);
            operand2= Convert.ToDouble(txtoperand2.Text);
            result= operand1 + operand2;
            txtresult.Text= result.ToString();
        }

    }
}
