using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DSA.TransportOptimizer.Algorithm;
using GraphLib = DSA.TransportOptimizer.Graph;

namespace DSA.TransportOptimizer.Forms
{
    public class FormFindPath : Form
    {
        // ─── CONTROLS M3 ─────────────────────────────────────────────
        private ComboBox cboStart;
        private ComboBox cboEnd;
        private Button btnRun;
        private Label lblStart;
        private Label lblEnd;
        private Label lblTotalCost;
        private Label lblPath;
        private TextBox txtTotalCost;
        private TextBox txtPath;
        private Label lblStatus;

        // ─── CONTROLS M4 ─────────────────────────────────────────────
        private CheckBox chkUseHeap;
        private Button btnLoadDemo;
        private Button btnShowLog;
        private Button btnExportLog;
        private ListBox lstSteps;
        private TextBox txtStepLog;
        private Panel pnlVisual;
        private TabControl tabResult;
        private TabPage tabSteps;
        private TabPage tabLog;
        private TabPage tabVisual;

        // ─── DATA ─────────────────────────────────────────────────────
        private GraphLib.Graph graph;
        private DijkstraService dijkstra;
        private PathResult lastResult;

        public FormFindPath(GraphLib.Graph graph)
        {
            this.graph = graph;
            this.dijkstra = new DijkstraService(graph);
            InitializeControls();
            LoadLocationsToCombo();
        }

        private void InitializeControls()
        {
            this.Text = "Tìm đường tối ưu";
            this.Size = new Size(620, 740);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(620, 740);

            // ── Nhập liệu ────────────────────────────────────────────
            lblStart = new Label()
            {
                Text = "Điểm xuất phát:",
                Location = new Point(20, 20),
                Size = new Size(120, 25)
            };
            cboStart = new ComboBox()
            {
                Location = new Point(150, 20),
                Size = new Size(220, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            lblEnd = new Label()
            {
                Text = "Điểm đích:",
                Location = new Point(20, 55),
                Size = new Size(120, 25)
            };
            cboEnd = new ComboBox()
            {
                Location = new Point(150, 55),
                Size = new Size(220, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // ── Toggle + Demo ─────────────────────────────────────────
            chkUseHeap = new CheckBox()
            {
                Text = "Dùng MinHeap",
                Location = new Point(150, 90),
                Size = new Size(130, 25),
                Checked = false
            };

            btnLoadDemo = new Button()
            {
                Text = "Nạp dữ liệu demo",
                Location = new Point(290, 87),
                Size = new Size(140, 30)
            };
            btnLoadDemo.Click += BtnLoadDemo_Click;

            // ── Nút tìm đường ─────────────────────────────────────────
            btnRun = new Button()
            {
                Text = "🔍 Tìm đường tối ưu",
                Location = new Point(150, 125),
                Size = new Size(180, 35),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRun.Click += BtnRun_Click;

            // ── Kết quả tổng hợp ──────────────────────────────────────
            lblTotalCost = new Label()
            {
                Text = "Tổng chi phí:",
                Location = new Point(20, 175),
                Size = new Size(120, 25)
            };
            txtTotalCost = new TextBox()
            {
                Location = new Point(150, 175),
                Size = new Size(200, 25),
                ReadOnly = true,
                BackColor = Color.LightYellow
            };

            lblPath = new Label()
            {
                Text = "Đường đi:",
                Location = new Point(20, 210),
                Size = new Size(120, 25)
            };
            txtPath = new TextBox()
            {
                Location = new Point(150, 210),
                Size = new Size(430, 25),
                ReadOnly = true,
                BackColor = Color.LightYellow
            };

            // ── Status ────────────────────────────────────────────────
            lblStatus = new Label()
            {
                Location = new Point(20, 245),
                Size = new Size(560, 25),
                ForeColor = Color.Red
            };

            // ── TabControl ────────────────────────────────────────────
            tabResult = new TabControl()
            {
                Location = new Point(20, 310),
                Size = new Size(570, 360)
            };

            // Tab 1 — Từng chặng
            tabSteps = new TabPage("📍 Từng chặng");
            lstSteps = new ListBox()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10),
                BackColor = Color.White
            };
            tabSteps.Controls.Add(lstSteps);

            // Tab 2 — Log thuật toán
            // ✅ Fix: màu sáng mặc định, chỉ đổi terminal khi có nội dung
            tabLog = new TabPage("📋 Log thuật toán");
            txtStepLog = new TextBox()
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9),
                BackColor = Color.White,
                ForeColor = Color.Black,
                Text = "Nhấn '📋 Xem log bước' để xem log thuật toán..."
            };
            tabLog.Controls.Add(txtStepLog);

            // Tab 3 — Trực quan
            tabVisual = new TabPage("🗺️ Trực quan");
            pnlVisual = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            pnlVisual.Paint += PnlVisual_Paint;
            tabVisual.Controls.Add(pnlVisual);

            tabResult.TabPages.Add(tabSteps);
            tabResult.TabPages.Add(tabLog);
            tabResult.TabPages.Add(tabVisual);

            // ── Nút Log + Export ──────────────────────────────────────
            btnShowLog = new Button()
            {
                Text = "📋 Xem log bước",
                Location = new Point(20, 275),   // ✅ đưa lên
                Size = new Size(140, 28)
            };
            btnShowLog.Click += BtnShowLog_Click;

            btnExportLog = new Button()
            {
                Text = "💾 Xuất log (.txt)",
                Location = new Point(170, 275),  // ✅ đưa lên
                Size = new Size(150, 28)
            };
            btnExportLog.Click += BtnExportLog_Click;

            // ── Thêm vào form ─────────────────────────────────────────
            this.Controls.AddRange(new Control[] {
                lblStart, cboStart,
                lblEnd, cboEnd,
                chkUseHeap, btnLoadDemo,
                btnRun,
                lblTotalCost, txtTotalCost,
                lblPath, txtPath,
                lblStatus,
                tabResult,
                btnShowLog, btnExportLog
            });
        }

        // ─── TÌM ĐƯỜNG ───────────────────────────────────────────────
        private void BtnRun_Click(object sender, EventArgs e)
        {
            if (cboStart.SelectedIndex < 0 || cboEnd.SelectedIndex < 0)
            { ShowError("Chọn điểm xuất phát và điểm đích!"); return; }

            int startIndex = ((ComboBoxItem)cboStart.SelectedItem).Index;
            int endIndex = ((ComboBoxItem)cboEnd.SelectedItem).Index;

            if (startIndex == endIndex)
            { ShowError("Điểm xuất phát và đích không được trùng!"); return; }

            // Toggle MinHeap
            if (chkUseHeap.Checked)
                lastResult = dijkstra.RunDijkstraWithMinHeap(startIndex, endIndex);
            else
                lastResult = dijkstra.RunDijkstra(startIndex, endIndex);

            DisplayResult(lastResult);
            DisplaySteps(lastResult);
            pnlVisual.Invalidate();

            // Tự chuyển sang tab chặng
            tabResult.SelectedTab = tabSteps;
        }

        // ─── XEM LOG ─────────────────────────────────────────────────
        private void BtnShowLog_Click(object sender, EventArgs e)
        {
            if (cboStart.SelectedIndex < 0 || cboEnd.SelectedIndex < 0)
            { ShowError("Chọn điểm trước khi xem log!"); return; }

            int startIndex = ((ComboBoxItem)cboStart.SelectedItem).Index;
            int endIndex = ((ComboBoxItem)cboEnd.SelectedItem).Index;

            List<string> logs = dijkstra.GetStepLogs(startIndex, endIndex);
            txtStepLog.Text = string.Join("\r\n", logs);

            // ✅ Fix: đổi sang terminal SAU KHI có nội dung
            txtStepLog.BackColor = Color.Black;
            txtStepLog.ForeColor = Color.LimeGreen;

            tabResult.SelectedTab = tabLog;
        }

        // ─── XUẤT LOG ────────────────────────────────────────────────
        private void BtnExportLog_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtStepLog.Text) ||
                txtStepLog.Text.StartsWith("Nhấn"))
            { ShowError("Chưa có log để xuất! Nhấn 'Xem log bước' trước."); return; }

            SaveFileDialog dlg = new SaveFileDialog()
            {
                Filter = "Text files (*.txt)|*.txt",
                FileName = $"dijkstra_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.IO.File.WriteAllText(dlg.FileName, txtStepLog.Text);
                    ShowSuccess($"Xuất log thành công: {dlg.FileName}");
                }
                catch (Exception ex)
                {
                    ShowError($"Lỗi xuất file: {ex.Message}");
                }
            }
        }

        // ─── NẠP DEMO ────────────────────────────────────────────────
        private void BtnLoadDemo_Click(object sender, EventArgs e)
        {
            graph.LoadDemoData();
            LoadLocationsToCombo();
            ClearResult();
            ShowSuccess("Đã nạp dữ liệu demo miền Nam (12 địa điểm)");

            MessageBox.Show(
                "Dữ liệu demo miền Nam:\n" +
                "• TP HCM ↔ Đồng Nai\n" +
                "• TP HCM ↔ Bình Dương\n" +
                "• TP HCM ↔ Long An\n" +
                "• Long An → Tiền Giang → Vĩnh Long → Cần Thơ\n" +
                "• Cần Thơ → An Giang → Kiên Giang\n\n" +
                "Thử tìm: TP HCM → Kiên Giang",
                "Dữ liệu demo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ─── HIỂN THỊ KẾT QUẢ ────────────────────────────────────────
        private void DisplayResult(PathResult result)
        {
            if (result.IsSuccess)
            {
                txtTotalCost.Text = result.TotalCost.ToString();
                txtTotalCost.BackColor = Color.LightGreen;
                txtPath.Text = string.Join(" → ", result.PathLabels);
                txtPath.BackColor = Color.LightGreen;
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = result.Message +
                    (chkUseHeap.Checked ? " [MinHeap]" : " [Dijkstra thường]");
            }
            else
            {
                txtTotalCost.Text = "";
                txtTotalCost.BackColor = Color.LightYellow;
                txtPath.Text = "";
                txtPath.BackColor = Color.LightYellow;
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = result.Message;
            }
        }

        // ─── HIỂN THỊ TỪNG CHẶNG ─────────────────────────────────────
        private void DisplaySteps(PathResult result)
        {
            lstSteps.Items.Clear();
            if (!result.IsSuccess) return;

            lstSteps.Items.Add("══════════════════════════════════════");
            lstSteps.Items.Add("  TUYẾN ĐƯỜNG TỐI ƯU");
            lstSteps.Items.Add("══════════════════════════════════════");

            for (int i = 0; i < result.EdgePath.Count; i++)
            {
                var edge = result.EdgePath[i];
                string from = result.PathLabels[i];
                string to = result.PathLabels[i + 1];
                lstSteps.Items.Add($"  Chặng {i + 1}: {from}  →  {to}");
                lstSteps.Items.Add($"           Chi phí chặng: {edge.Cost}");
                lstSteps.Items.Add("  ──────────────────────────────────");
            }

            lstSteps.Items.Add($"  Số chặng    : {result.EdgePath.Count}");
            lstSteps.Items.Add($"  Tổng chi phí: {result.TotalCost}");
            lstSteps.Items.Add("══════════════════════════════════════");
        }

        // ─── TRỰC QUAN HOÁ ────────────────────────────────────────────
        private void PnlVisual_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (lastResult == null || !lastResult.IsSuccess) return;

            int n = lastResult.PathLabels.Count;
            if (n == 0) return;

            int panelW = pnlVisual.Width;
            int panelH = pnlVisual.Height;
            int nodeR = 28;
            int spacing = panelW / (n + 1);
            int centerY = panelH / 2;

            Point[] points = new Point[n];
            for (int i = 0; i < n; i++)
                points[i] = new Point(spacing * (i + 1), centerY);

            // Vẽ cạnh
            Pen arrowPen = new Pen(Color.FromArgb(0, 120, 215), 2);
            arrowPen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;

            for (int i = 0; i < n - 1; i++)
            {
                g.DrawLine(arrowPen, points[i], points[i + 1]);

                var edge = lastResult.EdgePath[i];
                int midX = (points[i].X + points[i + 1].X) / 2;
                g.DrawString(
                    edge.Cost.ToString(),
                    new Font("Arial", 9, FontStyle.Bold),
                    Brushes.DarkRed,
                    midX - 10, centerY - 22
                );
            }

            // Vẽ node
            for (int i = 0; i < n; i++)
            {
                Color nodeColor;
                if (i == 0) nodeColor = Color.FromArgb(40, 167, 69);
                else if (i == n - 1) nodeColor = Color.FromArgb(220, 53, 69);
                else nodeColor = Color.FromArgb(0, 120, 215);

                g.FillEllipse(
                    new SolidBrush(nodeColor),
                    points[i].X - nodeR, points[i].Y - nodeR,
                    nodeR * 2, nodeR * 2
                );
                g.DrawEllipse(
                    new Pen(Color.White, 2),
                    points[i].X - nodeR, points[i].Y - nodeR,
                    nodeR * 2, nodeR * 2
                );

                string label = lastResult.PathLabels[i];
                SizeF textSize = g.MeasureString(label, new Font("Arial", 8));
                g.DrawString(
                    label,
                    new Font("Arial", 8, FontStyle.Bold),
                    Brushes.White,
                    points[i].X - textSize.Width / 2,
                    points[i].Y - textSize.Height / 2
                );

                if (i == 0)
                    g.DrawString("START", new Font("Arial", 8), Brushes.Green,
                        points[i].X - 15, centerY + nodeR + 5);
                else if (i == n - 1)
                    g.DrawString("END", new Font("Arial", 8), Brushes.Red,
                        points[i].X - 10, centerY + nodeR + 5);
            }

            arrowPen.Dispose();
        }

        // ─── HÀM HỖ TRỢ ──────────────────────────────────────────────
        private void LoadLocationsToCombo()
        {
            cboStart.Items.Clear();
            cboEnd.Items.Clear();
            GraphLib.Location[] locs = graph.GetAllLocations();
            for (int i = 0; i < locs.Length; i++)
            {
                cboStart.Items.Add(new ComboBoxItem($"[{i}] {locs[i].Name}", i));
                cboEnd.Items.Add(new ComboBoxItem($"[{i}] {locs[i].Name}", i));
            }
        }

        private void ClearResult()
        {
            txtTotalCost.Text = "";
            txtTotalCost.BackColor = Color.LightYellow;
            txtPath.Text = "";
            txtPath.BackColor = Color.LightYellow;
            lblStatus.Text = "";
            lstSteps.Items.Clear();

            // ✅ Fix: reset log về trạng thái sáng
            txtStepLog.Text = "Nhấn '📋 Xem log bước' để xem log thuật toán...";
            txtStepLog.BackColor = Color.White;
            txtStepLog.ForeColor = Color.Black;

            lastResult = null;
            pnlVisual.Invalidate();
        }

        private void ShowError(string msg)
        {
            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = msg;
        }

        private void ShowSuccess(string msg)
        {
            lblStatus.ForeColor = Color.Green;
            lblStatus.Text = msg;
        }
    }
}