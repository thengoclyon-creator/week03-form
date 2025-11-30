using System;
using System.Drawing;
using System.Windows.Forms;

namespace week03_form
{
    public partial class Form1 : Form
    {
        private Label lblListTitle;
        private Label lblListInfo;

        public Form1()
        {
            InitializeComponent();

            // Configure listView1 (designer created)
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.MultiSelect = false;
            listView1.HideSelection = false;

            // Ensure expected columns exist (create them if designer didn't)
            if (listView1.Columns.Count < 3)
            {
                listView1.Columns.Clear();
                listView1.Columns.Add("Last Name", 160);
                listView1.Columns.Add("First Name", 200);
                listView1.Columns.Add("Phone", 120);
            }
            else
            {
                listView1.Columns[0].Text = "Last Name";
                listView1.Columns[1].Text = "First Name";
                listView1.Columns[2].Text = "Phone";

                listView1.Columns[0].Width = 160;
                listView1.Columns[1].Width = 200;
                listView1.Columns[2].Width = 120;
            }

            // Add a title label above the ListView
            lblListTitle = new Label
            {
                Text = "List View Demo",
                Font = new Font(Font.FontFamily, 12f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(listView1.Left, Math.Max(0, listView1.Top - 26))
            };
            Controls.Add(lblListTitle);

            // Add an information label (e.g. item count)
            lblListInfo = new Label
            {
                Text = "Items: 0",
                AutoSize = true,
                Location = new Point(listView1.Left + Math.Max(0, listView1.Width - 120), Math.Max(0, listView1.Top - 24))
            };
            Controls.Add(lblListInfo);

            // Wire events
            btnXuat.Text = "Add Name";
            btnXuat.Click += BtnAddName_Click;
            listView1.SelectedIndexChanged += ListView1_SelectedIndexChanged;

            // Optional: preload example rows like the screenshot
            AddSampleItems();
            UpdateInfoLabel();
        }

        private void BtnAddName_Click(object sender, EventArgs e)
        {
            var last = txt1.Text.Trim();
            var first = txt2.Text.Trim();
            var phone = txt3.Text.Trim();

            if (string.IsNullOrEmpty(last) && string.IsNullOrEmpty(first))
            {
                MessageBox.Show("Please enter Last Name or First Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = new ListViewItem(last);
            item.SubItems.Add(first);
            item.SubItems.Add(phone);
            item.Tag = new { Last = last, First = first, Phone = phone };

            listView1.Items.Add(item);
            item.EnsureVisible();

            // clear inputs and focus
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            txt1.Focus();

            UpdateInfoLabel();
        }

        private void ListView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            var sel = listView1.SelectedItems[0];
            txt1.Text = sel.SubItems.Count > 0 ? sel.SubItems[0].Text : string.Empty;
            txt2.Text = sel.SubItems.Count > 1 ? sel.SubItems[1].Text : string.Empty;
            txt3.Text = sel.SubItems.Count > 2 ? sel.SubItems[2].Text : string.Empty;
        }

        private void AddSampleItems()
        {
            if (listView1.Items.Count > 0) return;

            var a = new ListViewItem("Ly");
            a.SubItems.Add("Thi Bong");
            a.SubItems.Add("23456");
            listView1.Items.Add(a);

            var b = new ListViewItem("Nguyen");
            b.SubItems.Add("Van Chinh");
            b.SubItems.Add("4555");
            listView1.Items.Add(b);

            var c = new ListViewItem("Tran");
            c.SubItems.Add("Chanh Truc");
            c.SubItems.Add("123456");
            listView1.Items.Add(c);

            UpdateInfoLabel();
        }

        private void UpdateInfoLabel()
        {
            if (lblListInfo != null)
                lblListInfo.Text = $"Items: {listView1.Items.Count}";
        }

        // Keep existing designer-wired handlers to avoid compile errors
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void checkBox3_CheckedChanged(object sender, EventArgs e) { }
        private void label5_Click_1(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }

        private void listView1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
