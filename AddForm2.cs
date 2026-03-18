using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Приложение
{
    public partial class AddForm2 : Form
    {
        public AddForm2()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            Form1 main = this.Owner as Form1;
            if (main != null)
            {
                DataRow nRow = main.cinemaDBDataSet.Sessions.NewRow();

                nRow["Film_id"] = int.Parse(textBox1.Text);
                nRow["Hall_id"] = int.Parse(textBox2.Text);
                nRow["Date"] = DateTime.Parse(textBox3.Text);
                nRow["Time"] = DateTime.Parse(textBox4.Text);
                nRow["Price"] = int.Parse(textBox5.Text);
                nRow["Free_Seats"] = int.Parse(textBox6.Text);

                main.cinemaDBDataSet.Sessions.Rows.Add(nRow);

                main.sessionsTableAdapter.Update(main.cinemaDBDataSet.Sessions);

                main.dataGridView3.Refresh(); 

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
            }
        }
    }
}
