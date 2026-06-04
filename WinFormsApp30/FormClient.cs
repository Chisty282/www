using Microsoft.EntityFrameworkCore.Diagnostics;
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
    public partial class FormClient : Form
    {
        private ZNagaeva1Context db = new ZNagaeva1Context();
        public FormClient()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            dataGridView1.DataSource = db.Tovars.ToList();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            FormAdd formAdd = new FormAdd();
            formAdd.ShowDialog();
            LoadData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Idtovar"].Value);
            this.Hide();
            FormEdit formEdit = new FormEdit();
            formEdit.ShowDialog();
            LoadData();

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
