using System;
using System.Drawing;
using System.Windows.Forms;

namespace NewtekERP.Forms
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Newtek ERP";
            Size = new Size(1000, 600);

            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 180,
                BackColor = Color.LightGray
            };

            string[] menus =
            {
                "Test",
                "Pending JC",
                "Report",
                "Admin Panel",
                "JC Manipulation",
                "Label Master",
                "Range Master"
            };

            int y = 20;
            foreach (var m in menus)
            {
                Button btn = new Button
                {
                    Text = m,
                    Left = 10,
                    Top = y,
                    Width = 160
                };
                sidebar.Controls.Add(btn);
                y += 40;
            }

            Button btnTest = new Button
            {
                Text = "Testing Screen",
                Left = 220,
                Top = 40
            };
            btnTest.Click += (s, e) => new TestingScreenForm().Show();

            Button btnParty = new Button
            {
                Text = "Party Master",
                Left = 220,
                Top = 90
            };
            btnParty.Click += (s, e) => new PartyMasterForm().Show();

            Button btnClass = new Button
            {
                Text = "Class Master",
                Left = 220,
                Top = 140
            };
            btnClass.Click += (s, e) => new ClassMasterForm().Show();

            Controls.AddRange(new Control[]
            {
                sidebar, btnTest, btnParty, btnClass
            });
        }
    }
}
