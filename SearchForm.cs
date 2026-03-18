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
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();
            cmbSearchIn.Items.AddRange(new string[] { "Фильмы", "Залы", "Сеансы", "Везде" });
            cmbSearchIn.SelectedIndex = 0; 
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            Form1 main = this.Owner as Form1;
            if (main == null) return;

            string searchText = tbSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Введите текст для поиска!");
                return;
            }

            string whereToSearch = cmbSearchIn.SelectedItem.ToString();
            bool foundAnywhere = false;

            ClearAllSelections(main);

            switch (whereToSearch)
            {
                case "Фильмы":
                    foundAnywhere = SearchInTable(main.dataGridView1, searchText);
                    if (foundAnywhere) main.tabControl1.SelectedTab = main.tabPage1;
                    break;

                case "Залы":
                    foundAnywhere = SearchInTable(main.dataGridView2, searchText);
                    if (foundAnywhere) main.tabControl1.SelectedTab = main.tabPage2;
                    break;

                case "Сеансы":
                    foundAnywhere = SearchInTable(main.dataGridView3, searchText);
                    if (foundAnywhere) main.tabControl1.SelectedTab = main.tabPage3;
                    break;

                case "Везде":
                    bool foundInFilms = SearchInTable(main.dataGridView1, searchText);
                    bool foundInHalls = SearchInTable(main.dataGridView2, searchText);
                    bool foundInSessions = SearchInTable(main.dataGridView3, searchText);

                    foundAnywhere = foundInFilms || foundInHalls || foundInSessions;

                    if (foundAnywhere)
                    {
                        string message = "Найдено:\n";
                        if (foundInFilms) message += "• в Фильмах\n";
                        if (foundInHalls) message += "• в Залах\n";
                        if (foundInSessions) message += "• в Сеансах\n";
                        MessageBox.Show(message, "Результаты поиска");
                    }
                    break;
            }

            if (!foundAnywhere)
            {
                MessageBox.Show($"Текст \"{searchText}\" не найден в разделе \"{whereToSearch}\".");
            }
        }

        private bool SearchInTable(DataGridView grid, string searchText)
        {
            bool found = false;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null &&
                        cell.Value.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        row.Selected = true;
                        found = true;
                        break;
                    }
                }
            }
            return found;
        }

        private void ClearAllSelections(Form1 main)
        {
            main.dataGridView1.ClearSelection();
            main.dataGridView2.ClearSelection();
            main.dataGridView3.ClearSelection();
        }
    }
}
        
    


