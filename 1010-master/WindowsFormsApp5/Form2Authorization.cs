using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form2Authorization : Form
    {
        public Form2Authorization()
        {
            InitializeComponent();
        }
        //Модель для взаимодействия с БД
        Model1 model = new Model1();

        //Метод загрузки данных в dataGridView1
        void StartLoad()
        {
            dataGridView1.DataSource = model.UsersHash.ToList();
        }

        private void Form2Authorization_Load(object sender, EventArgs e)
        {
            StartLoad();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Проверка на пустые поля
            if (textBox1.Text == "" ||
                textBox2.Text == "" ||
                textBox3.Text == "" )
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            UsersHash usersHash = new UsersHash();
            usersHash.Login = textBox1.Text;
            usersHash.Password = SHA256Builder.ConvertToHash(textBox2.Text);
            usersHash.FirstName = textBox3.Text;
            try
            {
                model.UsersHash.Add(usersHash);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                StartLoad();
            }
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            MessageBox.Show("Данные добавлены");
        }

private void buttonAuthorization_Click(object sender, EventArgs e)
{
    Form2Authorization form2 = new Form2Authorization();
    form2.ShowDialog();
}
    }
}

