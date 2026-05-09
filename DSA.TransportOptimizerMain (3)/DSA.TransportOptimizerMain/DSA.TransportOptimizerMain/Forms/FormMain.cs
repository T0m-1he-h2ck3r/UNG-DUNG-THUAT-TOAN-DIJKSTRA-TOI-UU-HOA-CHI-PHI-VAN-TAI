using System;
using System.Windows.Forms;
using System.Drawing;
using GraphLib = DSA.TransportOptimizer.Graph;

namespace DSA.TransportOptimizer.Forms
{
    public class FormMain : Form
    {
        private Button btnLocation;
        private Button btnRoute;
        private Button btnFindPath;
        private Label lblTitle;
        private Panel panelMenu;
        private GraphLib.Graph graph;

        public FormMain()
        {
            graph = new GraphLib.Graph(50);
            InitializeControls();
        }

        private void InitializeControls()
        {
            this.Text = "Tối ưu chi phí vận tải - Dijkstra";
            this.Size = new Size(400, 430);   // ✅ tăng chiều cao
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "HỆ THỐNG TỐI ƯU CHI PHÍ VẬN TẢI";
            lblTitle.Font = new Font("Arial", 13, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Size = new Size(380, 50);
            lblTitle.Location = new Point(10, 20);

            panelMenu = new Panel();
            panelMenu.Size = new Size(340, 295);  // ✅ tăng chiều cao
            panelMenu.Location = new Point(30, 80);
            panelMenu.BorderStyle = BorderStyle.FixedSingle;

            btnLocation = new Button();
            btnLocation.Text = "Quản lý địa điểm";
            btnLocation.Size = new Size(280, 50);
            btnLocation.Location = new Point(30, 15);
            btnLocation.Click += BtnLocation_Click;

            btnRoute = new Button();
            btnRoute.Text = "Quản lý tuyến đường";
            btnRoute.Size = new Size(280, 50);
            btnRoute.Location = new Point(30, 80);
            btnRoute.Click += BtnRoute_Click;

            btnFindPath = new Button();
            btnFindPath.Text = "Tìm đường tối ưu";
            btnFindPath.Size = new Size(280, 50);
            btnFindPath.Location = new Point(30, 145);
            btnFindPath.Click += BtnFindPath_Click;

            Button btnGraph = new Button();
            btnGraph.Text = "Xem Graph";
            btnGraph.Size = new Size(280, 50);
            btnGraph.Location = new Point(30, 210);  // ✅ đủ khoảng cách
            btnGraph.Click += (s, e) =>
            {
                new FormGraphView(graph).ShowDialog();
            };

            panelMenu.Controls.Add(btnLocation);
            panelMenu.Controls.Add(btnRoute);
            panelMenu.Controls.Add(btnFindPath);
            panelMenu.Controls.Add(btnGraph);
            this.Controls.Add(lblTitle);
            this.Controls.Add(panelMenu);
        }

        private void BtnLocation_Click(object sender, EventArgs e)
        {
            FormLocation f = new FormLocation(graph);
            f.ShowDialog();
        }

        private void BtnRoute_Click(object sender, EventArgs e)
        {
            FormRoute f = new FormRoute(graph);
            f.ShowDialog();
        }

        private void BtnFindPath_Click(object sender, EventArgs e)
        {
            FormFindPath f = new FormFindPath(graph);
            f.ShowDialog();
        }
    }
}