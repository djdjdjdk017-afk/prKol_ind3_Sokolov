using System;
using System.Windows.Forms;

namespace prKol_ind3_Sokolov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox_Result.ReadOnly = true;
        }

        private void button_Add_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out ComplexNumber z1, out ComplexNumber z2))
            {
                ComplexNumber result = z1.Add(z2);
                textBox_Result.Text = $"{z1} + {z2} = {result}";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out ComplexNumber z1, out ComplexNumber z2))
            {
                ComplexNumber result = z1.Subtract(z2);
                textBox_Result.Text = $"{z1} - {z2} = {result}";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out ComplexNumber z1, out ComplexNumber z2))
            {
                ComplexNumber result = z1.Multiply(z2);
                textBox_Result.Text = $"{z1} * {z2} = {result}";
            }
        }

        private bool GetNumbers(out ComplexNumber z1, out ComplexNumber z2)
        {
            z1 = null;
            z2 = null;

            if (!double.TryParse(textBox_Real1.Text, out double real1))
            {
                MessageBox.Show("Введите действительную часть первого числа!", "Ошибка");
                return false;
            }

            if (!double.TryParse(textBox_Imag1.Text, out double imag1))
            {
                MessageBox.Show("Введите мнимую часть первого числа!", "Ошибка");
                return false;
            }

            if (!double.TryParse(textBox_Real2.Text, out double real2))
            {
                MessageBox.Show("Введите действительную часть второго числа!", "Ошибка");
                return false;
            }

            if (!double.TryParse(textBox_Imag2.Text, out double imag2))
            {
                MessageBox.Show("Введите мнимую часть второго числа!", "Ошибка");
                return false;
            }

            z1 = new ComplexNumber(real1, imag1);
            z2 = new ComplexNumber(real2, imag2);
            return true;
        }
    }
}