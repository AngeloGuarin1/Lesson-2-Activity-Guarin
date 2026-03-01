using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Lesson_2_Activity_Guarin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxPrograms.Items.Add("BS Computer Science");
            comboBoxPrograms.Items.Add("BS Information Technology");
            comboBoxPrograms.Items.Add("BS Civil Engineering");
            comboBoxPrograms.Items.Add("BS Electrical Engineering");
            comboBoxPrograms.Items.Add("BS Mechanical Engineering");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            txtStudentNumber.Clear();
            txtCourseCode.Clear();
            txtUnits.Clear();
            txtTime.Clear();
            comboBoxPrograms.SelectedIndex = -1;
            pictureBox1.Image = null;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string data = txtStudentName.Text + " | " +
                          txtStudentNumber.Text + " | " +
                          comboBoxPrograms.Text + " | " +
                          txtCourseCode.Text + " | " +
                          txtUnits.Text + " Units | " +
                          txtTime.Text;

            listBox1.Items.Add(data);
        }
    }
}
