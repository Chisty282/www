using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp30.Models;

namespace WinFormsApp30
{

    public partial class Form1 : Form
    {
        private ZNagaeva1Context db = new ZNagaeva1Context();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            var admin = db.Admins.FirstOrDefault(p => p.Login == login && p.Password == password);
            if (admin != null) 
            {
                MessageBox.Show("добро пожаловать админ");
                FormClient formClient = new FormClient();
                formClient.Show();
                this.Hide();
                return;
            }
            var client = db.Clients.FirstOrDefault(p => p.Login == login && p.Password == password);
            if (client != null)
            {
                MessageBox.Show("добро пожаловать клиент");
                FormClient formClient = new FormClient();
                formClient.Show();
                this.Hide();
                return;
            }
            var seller = db.Sellers.FirstOrDefault(p => p.Login == login && p.Password == password);
            if (seller != null)
            {
                MessageBox.Show("добро пожаловать продавец");
                FormClient formClient = new FormClient();
                formClient.Show();
                this.Hide();
                return;
            }
            MessageBox.Show("неверный логин или пароль");
        }
    }
}
