using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Приложение.CinemaDBDataSetTableAdapters;

namespace Приложение
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dataGridView1.UserDeletingRow += dataGridView1_UserDeletingRow;
            dataGridView2.UserDeletingRow += dataGridView2_UserDeletingRow;
            dataGridView3.UserDeletingRow += dataGridView3_UserDeletingRow;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            this.sessionsTableAdapter.Fill(this.cinemaDBDataSet.Sessions);
            this.hallsTableAdapter.Fill(this.cinemaDBDataSet.Halls);
            this.filmsTableAdapter.Fill(this.cinemaDBDataSet.Films);

        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            
            filmsTableAdapter.Update(cinemaDBDataSet);
            hallsTableAdapter.Update(cinemaDBDataSet);
            sessionsTableAdapter.Update(cinemaDBDataSet);
        }

        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (MessageBox.Show("Удалить запись?", "Удаление",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning) == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void dataGridView2_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (MessageBox.Show("Удалить запись?", "Удаление",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning) == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void dataGridView3_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (MessageBox.Show("Удалить запись?", "Удаление",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning) == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                AddForm af = new AddForm();
                af.Owner = this;
                af.Show();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
                AddForm2 af = new AddForm2();
                af.Owner = this;
                af.Show();
            
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        
        {
            SearchForm sf = new SearchForm();
            sf.Owner = this;
            sf.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

