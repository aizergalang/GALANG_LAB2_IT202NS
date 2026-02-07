using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GALANG_LAB2_IT202NS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5, result;

            double.TryParse(textBox6.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            double absoluteValue1 = Math.Abs(num1);
            double absoluteValue2 = Math.Abs(num2);
            double absoluteValue3 = Math.Abs(num3);
            double absoluteValue4 = Math.Abs(num4);
            double absoluteValue5 = Math.Abs(num5);

            double squareRoot1 = Math.Sqrt(num1);
            double squareRoot2 = Math.Sqrt(num2);
            double squareRoot3 = Math.Sqrt(num3);
            double squareRoot4 = Math.Sqrt(num4);
            double squareRoot5 = Math.Sqrt(num5);

            double floorValue1 = Math.Floor(num1);
            double floorValue2 = Math.Floor(num2);
            double floorValue3 = Math.Floor(num3);
            double floorValue4 = Math.Floor(num4);
            double floorValue5 = Math.Floor(num5);

            double max1 = Math.Max(num1, num2);
            double max2 = Math.Max(max1, num3);
            double max3 = Math.Max(max2, num4);
            double max4 = Math.Max(max3, num5);

            double min1 = Math.Min(num1, num2);
            double min2 = Math.Min(min1, num3);
            double min3 = Math.Min(min2, num4);
            double min4 = Math.Min(min3, num5);


            labelResult.Text = ($"Absolute Value:  {absoluteValue1} , {absoluteValue2} , {absoluteValue3} , {absoluteValue4} , {absoluteValue5} \n " +
                                $"Square Root:   {squareRoot1} , {squareRoot2} , {squareRoot3} , {squareRoot4} , {squareRoot5} \n" +
                                $"Floor Value: {floorValue1} , {floorValue2} , {floorValue3} , {floorValue4} , {floorValue5},\n" +
                                $" Maximum:    {max4},\n" +
                               $"Minimum:  {min4}");


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox6.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            labelResult.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelResult_Click(object sender, EventArgs e)
        {

        }
    }
}
