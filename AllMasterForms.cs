using System;
using System.Drawing;
using System.Windows.Forms;
using NewtekERP.Models;
using NewtekERP.DataAccess;
using NewtekERP.Utils;

namespace NewtekERP.Forms
{
    public class ClassMasterForm : Form
    {
        TextBox txtClass;
        DataGridView dgv;

        public ClassMasterForm()
        {
            Text = "Class Master";
            Size = new Size(450, 350);
            StartPosition = FormStartPosition.CenterScreen;

            Label lbl = new Label
            {
                Text = "Class Name",
                Left = 20,
                Top = 20
            };

            txtClass = new TextBox
            {
                Left = 120,
                Top = 18,
                Width = 180
            };

            Button btnAdd = new Button
            {
                Text = "Add",
                Left = 310,
                Top = 16
            };

            dgv = new DataGridView
            {
                Left = 20,
                Top = 60,
                Width = 390,
                Height = 220,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtClass.Text))
                {
                    ValidationHelper.ShowWarning("Enter class name");
                    return;
                }

                DatabaseContext.ClassRepository.Add(
                    new ClassMaster { ClassName = txtClass.Text }
                );

                txtClass.Clear();
                LoadGrid();
            };

            Controls.AddRange(new Control[] { lbl, txtClass, btnAdd, dgv });
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = DatabaseContext.ClassRepository.GetAll();
        }
    }
}
