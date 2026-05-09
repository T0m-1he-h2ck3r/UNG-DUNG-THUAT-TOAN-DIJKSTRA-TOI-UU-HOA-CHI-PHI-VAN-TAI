using System;
using System.Windows.Forms;
using System.Drawing;
using GraphLib = DSA.TransportOptimizer.Graph;

namespace DSA.TransportOptimizer.Forms
{
    public class FormLocation : Form
    {
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnFind;
        private ListBox lstLocations;
        private Label lblId;
        private Label lblName;
        private Label lblDescription;
        private Label lblStatus;

        private GraphLib.Graph graph;

        public FormLocation(GraphLib.Graph graph)
        {
            this.graph = graph;
            InitializeControls();
            ReloadList();
        }

        private void InitializeControls()
        {
            this.Text = "Quản lý địa điểm";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;

            lblId = new Label() { Text = "Mã địa điểm:", Location = new Point(20, 20), Size = new Size(100, 25) };
            txtId = new TextBox() { Location = new Point(130, 20), Size = new Size(200, 25) };

            lblName = new Label() { Text = "Tên địa điểm:", Location = new Point(20, 60), Size = new Size(100, 25) };
            txtName = new TextBox() { Location = new Point(130, 60), Size = new Size(200, 25) };

            lblDescription = new Label() { Text = "Mô tả:", Location = new Point(20, 100), Size = new Size(100, 25) };
            txtDescription = new TextBox() { Location = new Point(130, 100), Size = new Size(200, 25) };

            btnAdd = new Button() { Text = "Thêm", Location = new Point(20, 140), Size = new Size(80, 30) };
            btnRemove = new Button() { Text = "Xóa", Location = new Point(110, 140), Size = new Size(80, 30) };
            btnFind = new Button() { Text = "Tìm", Location = new Point(200, 140), Size = new Size(80, 30) };

            btnAdd.Click += BtnAdd_Click;
            btnRemove.Click += BtnRemove_Click;
            btnFind.Click += BtnFind_Click;

            lstLocations = new ListBox() { Location = new Point(20, 190), Size = new Size(440, 180) };
            lstLocations.DoubleClick += LstLocations_DoubleClick;

            lblStatus = new Label() { Location = new Point(20, 380), Size = new Size(440, 25), ForeColor = Color.Red };

            this.Controls.AddRange(new Control[] {
                lblId, txtId, lblName, txtName, lblDescription, txtDescription,
                btnAdd, btnRemove, btnFind, lstLocations, lblStatus
            });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            string name = txtName.Text.Trim();
            string desc = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(id)) { ShowError("Mã không được trống!"); return; }
            if (string.IsNullOrEmpty(name)) { ShowError("Tên không được trống!"); return; }

            GraphLib.Location loc = new GraphLib.Location(id, name, desc);
            if (graph.NumVerts >= graph.MaxVertices)
            {
                ShowError("Thêm thất bại! Danh sách địa điểm đã đầy.");
                return;
            }
            bool success = graph.InsertVertex(loc);

            if (success) { ShowSuccess("Thêm thành công!"); ClearInputs(); ReloadList(); }
            else ShowError("Thêm thất bại! Mã hoặc tên đã tồn tại.");
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            string key = txtId.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                if (lstLocations.SelectedItem == null) { ShowError("Chọn địa điểm cần xóa!"); return; }
                key = GetIdFromListItem(lstLocations.SelectedItem.ToString());
            }

            int index = graph.FindVertex(key);
            if (index == -1) { ShowError("Không tìm thấy địa điểm!"); return; }

            if (MessageBox.Show($"Xóa '{key}'?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                graph.RemoveVertexByKey(key);
                ShowSuccess("Xóa thành công!");
                ClearInputs();
                ReloadList();
            }
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            string key = txtId.Text.Trim();
            if (string.IsNullOrEmpty(key)) key = txtName.Text.Trim();
            if (string.IsNullOrEmpty(key)) { ShowError("Nhập mã hoặc tên để tìm!"); return; }

            int index = graph.FindVertex(key);
            if (index == -1) { ShowError("Không tìm thấy!"); lstLocations.ClearSelected(); }
            else { lstLocations.SelectedIndex = index; ShowSuccess($"Tìm thấy tại index: {index}"); }
        }

        private void LstLocations_DoubleClick(object sender, EventArgs e)
        {
            if (lstLocations.SelectedItem == null) return;
            string id = GetIdFromListItem(lstLocations.SelectedItem.ToString());
            int index = graph.FindVertex(id);
            if (index == -1) return;
            GraphLib.Location loc = graph.GetLocation(index);
            txtId.Text = loc.Id;
            txtName.Text = loc.Name;
            txtDescription.Text = loc.Description;
        }

        private void ReloadList()
        {
            lstLocations.Items.Clear();
            GraphLib.Location[] locs = graph.GetAllLocations();
            for (int i = 0; i < locs.Length; i++)
            {
                string display = $"[{locs[i].Id}] {locs[i].Name}";
                if (!string.IsNullOrEmpty(locs[i].Description))
                    display += $" — {locs[i].Description}";
                lstLocations.Items.Add(display);
            }
        }

        private void ClearInputs() { txtId.Text = ""; txtName.Text = ""; txtDescription.Text = ""; }
        private void ShowError(string msg) { lblStatus.ForeColor = Color.Red; lblStatus.Text = msg; }
        private void ShowSuccess(string msg) { lblStatus.ForeColor = Color.Green; lblStatus.Text = msg; }
        private string GetIdFromListItem(string item)
        {
            if (string.IsNullOrEmpty(item)) return "";
            int start = item.IndexOf('[') + 1;
            int end = item.IndexOf(']');
            if (start < 1 || end < 0) return "";
            return item.Substring(start, end - start);
        }
    }
}