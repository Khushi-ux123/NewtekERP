using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NewtekERP.Forms
{
    public class PartyMasterForm : Form
    {
        TextBox txtName, txtContact, txtEmail, txtAddress;
        DataGridView dgv;
        List<Party> parties = new();

        public PartyMasterForm()
        {
            Text = "Party Master";
            Size = new Size(600, 400);
            StartPosition = FormStartPosition.CenterScreen;

            int y = 20;
            AddInput("Party Name", ref y, out txtName);
            AddInput("Contact Person", ref y, out txtContact);
            AddInput("Email", ref y, out txtEmail);
            AddInput("Address", ref y, out txtAddress);

            Button btnAdd = new Button
            {
                Text = "Add",
                Left = 400,
                Top = 20,
                Width = 120
            };
            btnAdd.Click += AddParty;

            dgv = new DataGridView
            {
                Left = 20,
                Top = 160,
                Width = 540,
                Height = 180,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[] { btnAdd, dgv });
            LoadGrid();
        }

        void AddInput(string label, ref int y, out TextBox txt)
        {
            Label lbl = new Label { Text = label, Left = 20, Top = y, Width = 120 };
            txt = new TextBox { Left = 150, Top = y - 3, Width = 220 };
            Controls.Add(lbl);
            Controls.Add(txt);
            y += 30;
        }

        void AddParty(object sender, EventArgs e)
        {
            parties.Add(new Party
            {
                PartyName = txtName.Text,
                ContactPerson = txtContact.Text,
                Email = txtEmail.Text,
                Address = txtAddress.Text,
                CreatedAt = DateTime.Now,
                Username = Environment.UserName
            });

            txtName.Clear();
            txtContact.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            LoadGrid();
        }

        void LoadGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = parties;
        }
    }

    public class Party
    {
        public string PartyName { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Username { get; set; }
    }
}
