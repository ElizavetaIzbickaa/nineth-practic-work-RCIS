using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using nineth_practic_work_RCIS.ModelEF;

namespace nineth_practic_work_RCIS
{
    public partial class Form2AddData : Form
    {
        public Form2AddData()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBox1.Text) || String.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Не задан файл с фотографией");
            }

            Model1 model = new Model1();    
            Student student = new Student();
            student.Name = textBox1.Text;
            student.Group_ = textBox2.Text;
            byte[] blmg = (byte[])new ImageConverter().ConvertTo(pictureBox1.Image, typeof(byte[]));   
            student.Photo = blmg;
            model.Student.Add(student);
            try
            {
                model.SaveChanges();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
            MessageBox.Show("Сохранено");
            textBox1.Text = "";
            textBox2.Text = "";
            pictureBox1.Image = null;   

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1Show form2 = new Form1Show();
            form2.Show();
            Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Выберите фото сотрудника";
            ofd.Filter = "Файлы JPG, PNG|*.jpg;*.png|Все файлы (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
                pictureBox1.Image = Image.FromFile(ofd.FileName);
        }
    }
}
