using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;
using ClosedXML.Excel;

namespace ContractViewerApp
{
    public partial class MainForm : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        public MainForm()
        {
            InitializeComponent();

            comboCategory.Items.AddRange(new string[] {
                "Category I - Civil Works/Turnkey Works Contracts/Store & Purchase (Costing Rs.5 Crore & above)",
                "Category II - Electrical/Mechanical Works/Maintenance/Service Contracts including Electronics/Instrumentation/Telecommunication/Manpower Supply, etc., Medical Equipment & Consultancy Contracts;  (Costing Rs.1 Crore & above)",
                "Category II - Medical Equipment (Costing Rs.0.5 Crore & above)",
                "Category II - Consultancy Contracts  (Costing Rs.1 Crore & above)",
                "Category III - Horticulture Works & Supply of Medicines (Costing Rs.10 lakhs  & above)",
            });
            comboCategory.SelectedIndex = 0;
            comboCategory.SelectedIndexChanged += comboCategory_SelectedIndexChanged;
            SetupAutoCompleteAgreementNo(comboCategory.Text);
            
            // Auto-Sizing
            dataGridContract.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtAgreementNo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left;  
            lblCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left;  
            btnFetch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportXlsx.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRemarks.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;    
            txtProgress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtRemarks.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        }

        private void btnFetch_Click(object sender, EventArgs e)
        {
            using var conn = new MySqlConnection(connStr);
            using var cmd = new MySqlCommand("GetContractDetails", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            string tableName = MapCategoryToTable(comboCategory.Text);
            cmd.Parameters.AddWithValue("@category_name", tableName);
            cmd.Parameters.AddWithValue("@agreement_no", txtAgreementNo.Text);

            var adapter = new MySqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            dataGridContract.DataSource = table;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using var conn = new MySqlConnection(connStr);
            using var cmd = new MySqlCommand("UpdateContractFields", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            string tableName = MapCategoryToTable(comboCategory.Text);
            cmd.Parameters.AddWithValue("@category_name", tableName);
            cmd.Parameters.AddWithValue("@agreement_no", txtAgreementNo.Text);
            cmd.Parameters.AddWithValue("@new_physical_progress", txtProgress.Text);
            cmd.Parameters.AddWithValue("@new_remarks", txtRemarks.Text);

            conn.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Update successful!");
        }

        private string MapCategoryToTable(string selectedCategory)
        {
            return selectedCategory switch
            {
                "Category I - Civil Works/Turnkey Works Contracts/Store & Purchase (Costing Rs.5 Crore & above)" => "Cat_1",
                "Category II - Electrical/Mechanical Works/Maintenance/Service Contracts including Electronics/Instrumentation/Telecommunication/Manpower Supply, etc., Medical Equipment & Consultancy Contracts;  (Costing Rs.1 Crore & above)" => "Cat_2_Elec_Mech",
                "Category II - Medical Equipment (Costing Rs.0.5 Crore & above)" => "Cat_2_Medical",
                "Category II - Consultancy Contracts  (Costing Rs.1 Crore & above)" => "Cat_2_Consultancy ",
                "Category III - Horticulture Works & Supply of Medicines (Costing Rs.10 lakhs  & above)" => "Cat_3",
                _ => throw new ArgumentException("Unknown category selected")
            };
        }

        private void comboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedCategory = comboCategory.Text;
            if (!string.IsNullOrEmpty(selectedCategory))
            {
                SetupAutoCompleteAgreementNo(selectedCategory);
            }
        }

        private void SetupAutoCompleteAgreementNo(string category)
        {
            txtAgreementNo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtAgreementNo.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection dataCollection = new AutoCompleteStringCollection();

            string table = MapCategoryToTable(category);
            if (string.IsNullOrEmpty(table)) return;

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = $"SELECT Agreement_No FROM {table}";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dataCollection.Add(reader.GetString(0));
                    }
                }
            }

            txtAgreementNo.AutoCompleteCustomSource = dataCollection;
        }



        private void btnExportXlsx_Click(object sender, EventArgs e)
        {
            if (dataGridContract.DataSource == null)
            {
                MessageBox.Show("No data to export.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = "ContractData.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Contracts");

                for (int i = 0; i < dataGridContract.Columns.Count; i++)
                {
                    ws.Cell(1, i + 1).Value = dataGridContract.Columns[i].HeaderText;
                }

                for (int i = 0; i < dataGridContract.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridContract.Columns.Count; j++)
                    {
                        ws.Cell(i + 2, j + 1).Value = dataGridContract.Rows[i].Cells[j].Value?.ToString();
                    }
                }

                wb.SaveAs(sfd.FileName);
                MessageBox.Show("Exported to Excel successfully.");
            }
        }

    }
}
