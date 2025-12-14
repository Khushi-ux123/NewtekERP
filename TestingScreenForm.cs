using System;
using System.Drawing;
using System.Drawing.Printing;   // ✅ REQUIRED
using System.Windows.Forms;
using System.IO;
using System.Text;
using NewtekERP.Models;
using NewtekERP.DataAccess;


namespace NewtekERP.Forms
{
    public class TestingScreenForm : Form
    {
        private TextBox txtPoints, txtSet, txtQuantity;
        private TextBox txtBD, txtPriVol, txtExc, txtRatioErr, txtPhaseErr, txtClass;
        private DataGridView dgvGrid;

        private TestingScreenData currentData = new TestingScreenData();

        public TestingScreenForm()
        {
            SetupUI();
            RefreshGrid();
        }

        private void SetupUI()
        {
            Text = "Testing Screen";
            Size = new Size(1200, 750);
            StartPosition = FormStartPosition.CenterScreen;

            // ================= INPUT PANEL =================
            Panel inputPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 280,
                Padding = new Padding(10)
            };

            int y = 15;
            AddInput(inputPanel, "Points", ref y, out txtPoints);
            AddInput(inputPanel, "Set", ref y, out txtSet);
            AddInput(inputPanel, "Quantity", ref y, out txtQuantity);

            AddInput(inputPanel, "BD %", ref y, out txtBD);
            AddInput(inputPanel, "Pri.Vol %", ref y, out txtPriVol);
            AddInput(inputPanel, "Excitation %", ref y, out txtExc);
            AddInput(inputPanel, "Ratio Error %", ref y, out txtRatioErr);
            AddInput(inputPanel, "Phase Error (MIN)", ref y, out txtPhaseErr);
            AddInput(inputPanel, "Class", ref y, out txtClass);

            txtQuantity.ReadOnly = true;
            txtPoints.TextChanged += (s, e) => AutoCalculate();
            txtSet.TextChanged += (s, e) => AutoCalculate();

            Controls.Add(inputPanel);

            // ================= GRID =================
            dgvGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvGrid.Columns.Add("SrNo", "Sr.No");
            dgvGrid.Columns.Add("BD", "BD %");
            dgvGrid.Columns.Add("PriVol", "Pri.Vol %");
            dgvGrid.Columns.Add("Exc", "Excitation %");
            dgvGrid.Columns.Add("RatioErr", "Ratio Error %");
            dgvGrid.Columns.Add("PhaseErr", "Phase Error (MIN)");
            dgvGrid.Columns.Add("Class", "Class");
            dgvGrid.Columns.Add("Status", "Status");

            Controls.Add(dgvGrid);

            // ================= BUTTON PANEL =================
            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70
            };

            Button btnNew = new Button
            {
                Text = "New",
                Width = 120,
                Height = 35,
                Left = 20,
                Top = 15
            };
            btnNew.Click += (s, e) => ClearInputs();

            Button btnSave = new Button
            {
                Text = "Save",
                Width = 120,
                Height = 35,
                Left = 160,
                Top = 15
            };
            btnSave.Click += (s, e) => SaveData();

            Button btnPrint = new Button
            {
                Text = "Print",
                Width = 120,
                Height = 35,
                Left = 300,
                Top = 15
            };
            btnPrint.Click += (s, e) => PrintGrid();

            Button btnExport = new Button
            {
                Text = "Export to Excel",
                Width = 150,
                Height = 35,
                Left = 440,
                Top = 15
            };
            btnExport.Click += (s, e) => ExportToExcel();

            buttonPanel.Controls.AddRange(new Control[]
            {
                btnNew, btnSave, btnPrint, btnExport
            });

            Controls.Add(buttonPanel);
        }

        private void AddInput(Panel panel, string label, ref int y, out TextBox txt)
        {
            Label lbl = new Label
            {
                Text = label,
                Left = 20,
                Top = y,
                Width = 140
            };

            txt = new TextBox
            {
                Left = 170,
                Top = y - 3,
                Width = 150
            };

            panel.Controls.Add(lbl);
            panel.Controls.Add(txt);
            y += 28;
        }

        // ================= AUTO CALC =================
        private void AutoCalculate()
        {
            int points = int.TryParse(txtPoints.Text, out var p) ? p : 0;
            int set = int.TryParse(txtSet.Text, out var s) ? s : 0;

            txtQuantity.Text = (points * set).ToString();
        }

        // ================= CLEAR =================
        private void ClearInputs()
        {
            txtPoints.Clear();
            txtSet.Clear();
            txtQuantity.Clear();
            txtBD.Clear();
            txtPriVol.Clear();
            txtExc.Clear();
            txtRatioErr.Clear();
            txtPhaseErr.Clear();
            txtClass.Clear();

            currentData = new TestingScreenData();
        }

        // ================= SAVE =================
        private void SaveData()
        {
            currentData.BDPercentage = decimal.TryParse(txtBD.Text, out var bd) ? bd : 0;
            currentData.PriVolPercentage = decimal.TryParse(txtPriVol.Text, out var pv) ? pv : 0;
            currentData.ExcitationPercentage = decimal.TryParse(txtExc.Text, out var ex) ? ex : 0;
            currentData.RatioErrorPercentage = decimal.TryParse(txtRatioErr.Text, out var re) ? re : 0;
            currentData.PhaseErrorMin = decimal.TryParse(txtPhaseErr.Text, out var pe) ? pe : 0;
            currentData.ClassName = txtClass.Text;
            currentData.GridStatus = "OK";

            DatabaseContext.TestingScreenRepository.Add(currentData);
            RefreshGrid();

            MessageBox.Show("Record saved successfully", "Save");
            ClearInputs();
        }

        // ================= GRID =================
        private void RefreshGrid()
        {
            dgvGrid.Rows.Clear();
            int sr = 1;

            foreach (var item in DatabaseContext.TestingScreenRepository.GetAll())
            {
                dgvGrid.Rows.Add(
                    sr++,
                    item.BDPercentage,
                    item.PriVolPercentage,
                    item.ExcitationPercentage,
                    item.RatioErrorPercentage,
                    item.PhaseErrorMin,
                    item.ClassName,
                    item.GridStatus
                );
            }
        }

        // ================= PRINT =================
        private void PrintGrid()
        {
            PrintPreviewDialog preview = new PrintPreviewDialog();
            PrintDocument doc = new PrintDocument();

            doc.PrintPage += (s, e) =>
            {
                e.Graphics.DrawString(
                    "Testing Screen Report",
                    new Font("Arial", 14),
                    Brushes.Black,
                    100, 50
                );
            };

            preview.Document = doc;
            preview.ShowDialog();
        }

        // ================= EXPORT =================
        private void ExportToExcel()
        {
            if (dgvGrid.Rows.Count == 0)
            {
                MessageBox.Show("No data to export");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Files (*.csv)|*.csv",
                FileName = "TestingScreenData.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewColumn col in dgvGrid.Columns)
                sb.Append(col.HeaderText + ",");

            sb.AppendLine();

            foreach (DataGridViewRow row in dgvGrid.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                    sb.Append(cell.Value + ",");

                sb.AppendLine();
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Excel exported successfully");
        }
    }
}
