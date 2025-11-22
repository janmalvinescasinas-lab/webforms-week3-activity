using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
          string input = button1 Text;
          string Quiz1 = textBox1.Text;
          string Quiz2 = textBox2.Text;
          string Quiz3 = textBox3.Text;



 
          int Quiz1 = Convert.ToInt32(textBox1.Text);
          int Quiz2 = Convert.ToInt32(textBox2.Text);
          int Quiz3 = Convert.ToInt32(textBox3.Text);



          double sum = (Quiz1 + Quiz2 + Quiz3) / 3.0;

         if (sum >90)
         {
          MessageBox.Show("Average:" + sum.ToString("F2") + "/nGrade", "Result", MessageBoxButtons.OK, MessageBoxIcon, SystemInformation)
        }
         else if (sum = > 80 );

        private void label2_Click(object sender, EventArgs e)
        {
         MessageBox.Show(" Average ")
        }

        private void label3_Click(object sender, EventArgs e)
        {
        
        }

        private void label1_Click(object sender, EventArgs e)
        {
        


        private void Form1_Load(object sender, EventArgs e)
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
        
        }