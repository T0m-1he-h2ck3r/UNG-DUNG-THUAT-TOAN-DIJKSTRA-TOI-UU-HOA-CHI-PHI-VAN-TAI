using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using GraphLib = DSA.TransportOptimizer.Graph;

namespace DSA.TransportOptimizer.Forms
{
    public class FormRoute : Form
    {
        private ComboBox cboFrom;
        private ComboBox cboTo;
        private TextBox txtCost;
        private CheckBox chkBidirectional;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnRemove;
        private ListBox lstRoutes;
        private Label lblFrom;
        private Label lblTo;
        private Label lblCost;
        private Label lblStatus;
        private Button btnToggleDirection;

        private GraphLib.Graph graph;

        public FormRoute(GraphLib.Graph graph)
        {
            this.graph = graph;
            InitializeControls();
            LoadLocationsToCombo();
            ReloadRouteList();
        }

        private void InitializeControls()
        {
            this.Text = "Quản lý tuyến đường";
            this.Size = new Size(500, 480);
            this.StartPosition = FormStartPosition.CenterParent;

            lblFrom = new Label() { Text = "Điểm đầu:", Location = new Point(20, 20), Size = new Size(100, 25) };
            cboFrom = new ComboBox() { Location = new Point(130, 20), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            lblTo = new Label() { Text = "Điểm đến:", Location = new Point(20, 60), Size = new Size(100, 25) };
            cboTo = new ComboBox() { Location = new Point(130, 60), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            lblCost = new Label() { Text = "Chi phí:", Location = new Point(20, 100), Size = new Size(100, 25) };
            txtCost = new TextBox() { Location = new Point(130, 100), Size = new Size(200, 25) };

            chkBidirectional = new CheckBox() { Text = "Hai chiều", Location = new Point(130, 135), Checked = false };

            btnAdd = new Button() { Text = "Thêm", Location = new Point(20, 165), Size = new Size(80, 30) };
            btnUpdate = new Button() { Text = "Sửa chi phí", Location = new Point(110, 165), Size = new Size(90, 30) };
            btnToggleDirection = new Button() { Text = "Đổi chiều", Location = new Point(210, 165), Size = new Size(90, 30) };
            btnRemove = new Button() { Text = "Xóa", Location = new Point(300, 165), Size = new Size(80, 30) };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnToggleDirection.Click += BtnToggleDirection_Click;
            btnRemove.Click += BtnRemove_Click;

            lstRoutes = new ListBox() { Location = new Point(20, 210), Size = new Size(440, 200) };
            lstRoutes.DoubleClick += LstRoutes_DoubleClick;

            lblStatus = new Label() { Location = new Point(20, 420), Size = new Size(440, 25), ForeColor = Color.Red };

            this.Controls.AddRange(new Control[] {
            lblFrom, cboFrom, lblTo, cboTo, lblCost, txtCost,
            chkBidirectional,
            btnAdd, btnUpdate, btnToggleDirection, btnRemove, 
            lstRoutes, lblStatus
            });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (cboFrom.SelectedIndex < 0 || cboTo.SelectedIndex < 0)
            { ShowError("Chọn điểm đầu và điểm đến!"); return; }

            if (!int.TryParse(txtCost.Text.Trim(), out int cost))
            { ShowError("Chi phí phải là số nguyên!"); return; }

            int fromIndex = ((ComboBoxItem)cboFrom.SelectedItem).Index;
            int toIndex = ((ComboBoxItem)cboTo.SelectedItem).Index;

            if (fromIndex == toIndex)
            {
                ShowError("Điểm đầu và điểm đến không được trùng nhau!");
                return;
            }

            bool success = graph.InsertEdge(fromIndex, toIndex, cost, chkBidirectional.Checked);
            if (success) { ShowSuccess("Thêm tuyến thành công!"); txtCost.Text = ""; ReloadRouteList(); }
            else ShowError("Thêm thất bại! Tuyến đã tồn tại hoặc dữ liệu không hợp lệ.");
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (lstRoutes.SelectedItem == null) { ShowError("Chọn tuyến cần sửa!"); return; }
            if (!int.TryParse(txtCost.Text.Trim(), out int newCost)) { ShowError("Chi phí phải là số nguyên!"); return; }

            GraphLib.Edge selectedEdge = (GraphLib.Edge)((ComboBoxItem)lstRoutes.SelectedItem).Tag;
            bool success = graph.UpdateEdgeCost(selectedEdge.FromIndex, selectedEdge.ToIndex, newCost, chkBidirectional.Checked);
            if (success) 
            {
                ShowSuccess("Cập nhật thành công!");

                txtCost.Text = "";

                ReloadRouteList();
            }
            else ShowError("Cập nhật thất bại!");
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lstRoutes.SelectedItem == null) { ShowError("Chọn tuyến cần xóa!"); return; }

            GraphLib.Edge selectedEdge = (GraphLib.Edge)((ComboBoxItem)lstRoutes.SelectedItem).Tag;
            if (MessageBox.Show($"Xóa tuyến '{selectedEdge}'?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool success = graph.RemoveEdge(selectedEdge.FromIndex, selectedEdge.ToIndex, chkBidirectional.Checked);
                if (success) { ShowSuccess("Xóa thành công!"); ReloadRouteList(); }
                else ShowError("Xóa thất bại!");
            }
        }

        private void BtnToggleDirection_Click(object sender, EventArgs e)
        {
            if (lstRoutes.SelectedItem == null)
            { ShowError("Chọn tuyến cần đổi chiều!"); return; }

            GraphLib.Edge selectedEdge =
                (GraphLib.Edge)((ComboBoxItem)lstRoutes.SelectedItem).Tag;

            // ✅ Đọc trạng thái TRƯỚC khi toggle
            bool wasBidirectional = selectedEdge.IsBidirectional;

            bool success = graph.ToggleEdgeDirection(
                selectedEdge.FromIndex,
                selectedEdge.ToIndex
            );

            if (success)
            {
                // ✅ Thông báo rõ đổi từ đâu sang đâu
                string fromName = selectedEdge.FromName;
                string toName = selectedEdge.ToName;

                if (wasBidirectional)
                    ShowSuccess($"Đã đổi: {fromName} ↔ {toName}  →  {fromName} → {toName} (1 chiều)");
                else
                    ShowSuccess($"Đã đổi: {fromName} → {toName}  →  {fromName} ↔ {toName} (2 chiều)");

                ReloadRouteList();
            }
            else
            {
                ShowError("Đổi chiều thất bại!");
            }
        }

        private void LstRoutes_DoubleClick(object sender, EventArgs e)
        {
            if (lstRoutes.SelectedItem == null) return;
            GraphLib.Edge edge = (GraphLib.Edge)((ComboBoxItem)lstRoutes.SelectedItem).Tag;
            txtCost.Text = edge.Cost.ToString();

            // ✅ Fix — tìm đúng item theo Index thay vì gán thẳng
            for (int i = 0; i < cboFrom.Items.Count; i++)
                if (((ComboBoxItem)cboFrom.Items[i]).Index == edge.FromIndex)
                { cboFrom.SelectedIndex = i; break; }

            for (int i = 0; i < cboTo.Items.Count; i++)
                if (((ComboBoxItem)cboTo.Items[i]).Index == edge.ToIndex)
                { cboTo.SelectedIndex = i; break; }
        }

        private void LoadLocationsToCombo()
        {
            cboFrom.Items.Clear();
            cboTo.Items.Clear();
            GraphLib.Location[] locs = graph.GetAllLocations();
            for (int i = 0; i < locs.Length; i++)
            {
                cboFrom.Items.Add(new ComboBoxItem($"[{i}] {locs[i].Name}", i));
                cboTo.Items.Add(new ComboBoxItem($"[{i}] {locs[i].Name}", i));
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadLocationsToCombo();   // refresh lại combo mỗi lần mở form
            ReloadRouteList();
        }



        private void ReloadRouteList()
        {
            // 🔥 1. LƯU selection hiện tại (PASTE NGAY ĐẦU HÀM)
            int selectedIndex = lstRoutes.SelectedIndex;

            lstRoutes.Items.Clear();

            var edges = graph.GetAllEdges();

            // 🔥 2. LOOP giữ nguyên logic cũ
            foreach (GraphLib.Edge e in edges)
            {
                GraphLib.Location fromLoc = graph.GetLocation(e.FromIndex);
                GraphLib.Location toLoc = graph.GetLocation(e.ToIndex);

                e.FromName = fromLoc != null ? fromLoc.Name : e.FromIndex.ToString();
                e.ToName = toLoc != null ? toLoc.Name : e.ToIndex.ToString();

                // ✅ Kiểm tra có phải cạnh 2 chiều không
                e.IsBidirectional =
                    graph.AdjMatrix[e.FromIndex, e.ToIndex] != graph.INFValue &&
                    graph.AdjMatrix[e.ToIndex, e.FromIndex] != graph.INFValue;

                lstRoutes.Items.Add(new ComboBoxItem(e.ToString(), e));
            }

            // 🔥 3. RESTORE selection (PASTE CUỐI HÀM)
            if (selectedIndex >= 0 && selectedIndex < lstRoutes.Items.Count)
            {
                lstRoutes.SelectedIndex = selectedIndex;
            }
        }

        private void ShowError(string msg) { lblStatus.ForeColor = Color.Red; lblStatus.Text = msg; }
        private void ShowSuccess(string msg) { lblStatus.ForeColor = Color.Green; lblStatus.Text = msg; }
    }
}