using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Приложение
{
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void AddBln_Click(object sender, EventArgs e)
        {

            {
                Form1 main = this.Owner as Form1;
                if (main != null)
                {
                    DataRow nRow = main.cinemaDBDataSet.Tables[0].NewRow();
                    int rc = main.dataGridView1.RowCount + 1;
                    nRow[0] = rc;
                    nRow[1] = tbName.Text;
                    nRow[2] = Duration.Text;
                    nRow[3] = Age.Text;
                    nRow[4] = Genre.Text;
                    main.cinemaDBDataSet.Tables[0].Rows.Add(nRow);
                    main.filmsTableAdapter.Update(main.cinemaDBDataSet.Films);
                    main.cinemaDBDataSet.Tables[0].AcceptChanges();
                    main.dataGridView1.Refresh();
                    tbName.Text = "";
                    Duration.Text = "";
                    Age.Text = "";
                    Genre.Text = "";
                }
            }

        }

        private void CloseBln_Click(object sender, EventArgs e)
        {
            
           Close();
            
        }
    }
}
