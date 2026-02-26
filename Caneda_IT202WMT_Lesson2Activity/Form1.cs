using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caneda_IT202WMT_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Bachelor of Science in Information Security");
            comboBox1.Items.Add("Bachelor of Science in Computer Science");
            comboBox1.Items.Add("Bachelor of Science in Software Development");
            comboBox1.Items.Add("Bachelor of Science in Computer Forensics");
            comboBox1.Items.Add("Bachelor of Science in Computer Engineering");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string result = "";
            foreach (Control c in this.Controls)
            {
                if (c is TextBox) {
                    result += c.Text + Environment.NewLine;
                }
            }
            MessageBox.Show(result);
        }

        private void new_or_cancelButton_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();

                }
            }
        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (new OpenFileDialog().ShowDialog() == DialogResult.OK)
                pictureBox1.ImageLocation = new OpenFileDialog().FileName;
        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            
        }

        private void total_units_TextChanged(object sender, EventArgs e)
        {

        }

        private void total_tuition_and_fees_TextChanged(object sender, EventArgs e)
        {

        }

        private void total_school_fees_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
