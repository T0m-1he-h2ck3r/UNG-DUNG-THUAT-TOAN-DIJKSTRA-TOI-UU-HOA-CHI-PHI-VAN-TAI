using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GraphLib = DSA.TransportOptimizer.Graph;

namespace DSA.TransportOptimizer.Forms
{
    public class FormGraphView : Form
    {
        private GraphLib.Graph graph;

        public FormGraphView(GraphLib.Graph graph)
        {
            this.graph = graph;
            this.Text = "Hiển thị Graph";
            this.Size = new Size(700, 700);   // ✅ tăng size form
            this.StartPosition = FormStartPosition.CenterParent;
            this.DoubleBuffered = true;
            this.MinimumSize = new Size(500, 500);
            this.Resize += (s, e) => this.Invalidate(); // vẽ lại khi resize
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawGraph(e.Graphics);
        }

        private void DrawGraph(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.Clear(Color.White);

            var locations = graph.GetAllLocations();
            var edges = graph.GetAllEdges();
            int n = locations.Length;

            if (n == 0)
            {
                g.DrawString(
                    "Chưa có dữ liệu địa điểm",
                    new Font("Arial", 12), Brushes.Gray,
                    this.ClientSize.Width / 2 - 100,
                    this.ClientSize.Height / 2
                );
                return;
            }

            // ── Tính toán kích thước node động theo tên dài nhất ───────
            Font nodeFont = new Font("Arial", 8, FontStyle.Bold);
            Font costFont = new Font("Arial", 8, FontStyle.Bold);
            Font labelFont = new Font("Arial", 8);

            // Tìm chiều rộng tên dài nhất để tính nodeW
            float maxW = 0;
            foreach (var loc in locations)
            {
                SizeF ts = g.MeasureString(loc.Name, nodeFont);
                if (ts.Width > maxW) maxW = ts.Width;
            }
            int nodeW = (int)(maxW + 16);  // padding 8px mỗi bên
            int nodeH = 24;                // chiều cao cố định

            // ── Tính toạ độ các node trên vòng tròn ────────────────────
            int clientW = this.ClientSize.Width;
            int clientH = this.ClientSize.Height;
            int centerX = clientW / 2;
            int centerY = clientH / 2;
            // bán kính đủ lớn để các node không chồng lên nhau
            int radius = Math.Min(centerX, centerY) - nodeW / 2 - 20;

            Point[] points = new Point[n];
            for (int i = 0; i < n; i++)
            {
                double angle = 2 * Math.PI * i / n - Math.PI / 2;
                points[i] = new Point(
                    centerX + (int)(radius * Math.Cos(angle)),
                    centerY + (int)(radius * Math.Sin(angle))
                );
            }

            // ── Vẽ cạnh ────────────────────────────────────────────────
            Pen edgePen = new Pen(Color.FromArgb(160, 100, 100, 210), 1.5f);

            foreach (var edge in edges)
            {
                Point p1 = points[edge.FromIndex];
                Point p2 = points[edge.ToIndex];
                g.DrawLine(edgePen, p1, p2);

                // Chi phí ở giữa cạnh — offset nhẹ để không bị chồng
                int midX = (p1.X + p2.X) / 2 + 4;
                int midY = (p1.Y + p2.Y) / 2 - 10;
                g.DrawString(
                    edge.Cost.ToString(), costFont,
                    Brushes.DarkRed, midX, midY
                );
            }

            // ── Vẽ node ────────────────────────────────────────────────
            for (int i = 0; i < n; i++)
            {
                int x = points[i].X - nodeW / 2;
                int y = points[i].Y - nodeH / 2;

                // Nền node
                g.FillRoundedRect(
                    new SolidBrush(Color.FromArgb(0, 120, 215)),
                    x, y, nodeW, nodeH, 8
                );
                g.DrawRoundedRect(
                    new Pen(Color.White, 1.5f),
                    x, y, nodeW, nodeH, 8
                );

                // Tên node — căn giữa
                SizeF ts = g.MeasureString(locations[i].Name, nodeFont);
                g.DrawString(
                    locations[i].Name, nodeFont,
                    Brushes.White,
                    points[i].X - ts.Width / 2,
                    points[i].Y - ts.Height / 2
                );
            }

            edgePen.Dispose();
            nodeFont.Dispose();
            costFont.Dispose();
            labelFont.Dispose();
        }
    }

    // ── Extension methods để vẽ hình chữ nhật bo góc ──────────────────
    internal static class GraphicsExtensions
    {
        public static void FillRoundedRect(
            this Graphics g, Brush brush,
            int x, int y, int w, int h, int r)
        {
            using (var path = new GraphicsPath())
            {
                path.AddArc(x, y, r * 2, r * 2, 180, 90);
                path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
                path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();
                g.FillPath(brush, path);
            }
        }

        public static void DrawRoundedRect(
            this Graphics g, Pen pen,
            int x, int y, int w, int h, int r)
        {
            using (var path = new GraphicsPath())
            {
                path.AddArc(x, y, r * 2, r * 2, 180, 90);
                path.AddArc(x + w - r * 2, y, r * 2, r * 2, 270, 90);
                path.AddArc(x + w - r * 2, y + h - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(x, y + h - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();
                g.DrawPath(pen, path);
            }
        }
    }
}